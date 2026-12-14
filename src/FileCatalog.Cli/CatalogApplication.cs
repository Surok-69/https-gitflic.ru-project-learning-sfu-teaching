using FileCatalog.Core;

namespace FileCatalog.Cli;

public sealed class CatalogApplication
{
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly TextWriter _error;
    private readonly CatalogRepository _repository = new();
    private readonly ItemParser _parser = new();

    public CatalogApplication(TextReader input, TextWriter output, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);
        _input = input; _output = output; _error = error;
    }

    public int Run(string[] args)
    {
        if (args.Length == 0) return RunMenu();
        if (args.Length == 1 && args[0] == "--help") { ShowHelp(); return 0; }
        if (args.Length == 2 && args[0] == "--import") return Import(args[1], null);
        if (args.Length == 4 && args[0] == "--import" && args[2] == "--metrics")
            return Import(args[1], args[3]);
        _error.WriteLine("Неверные аргументы. Используйте --help.");
        return 2;
    }

    private int RunMenu()
    {
        while (true)
        {
            _output.WriteLine("\n1 — Добавить запись\n2 — Показать всё\n3 — Удалить по имени\n4 — Загрузить файл\n0 — Выход");
            string? choice = Ask("Ваш выбор: ");
            if (choice is null or "0") return 0;
            switch (choice)
            {
                case "1": AddRecord(); break;
                case "2": ShowAll(); break;
                case "3": Remove(); break;
                case "4": Import(Ask("Путь к UTF-8-файлу: ") ?? "", null); break;
                default: _output.WriteLine("Выберите пункт от 0 до 4."); break;
            }
        }
    }

    private string? Ask(string prompt)
    {
        _output.Write(prompt);
        return _input.ReadLine()?.Trim();
    }

    private void AddRecord()
    {
        _output.WriteLine("Пример: F \"отчёт.txt\" 2026.12.08 2048");
        try { _repository.Add(_parser.Parse(Ask("Запись: "))); _output.WriteLine("Добавлено."); }
        catch (ItemFormatException ex) { _output.WriteLine($"Ошибка: {ex.Message}"); }
    }

    private void ShowAll()
    {
        _output.WriteLine(FormattableString.Invariant($"Всего записей: {_repository.Count}"));
        foreach (CatalogItem item in _repository.GetAll()) _output.WriteLine(item.ToRecord());
    }

    private void Remove()
    {
        string? name = Ask("Имя (без кавычек, регистр учитывается): ");
        if (name is null) return;
        _output.WriteLine(FormattableString.Invariant($"Удалено: {_repository.RemoveByName(name)}"));
    }

    private int Import(string path, string? metricsPath)
    {
        try
        {
            var importer = new CatalogImporter(_parser);
            ImportResult result = ImportMetrics.Measure(importer, _repository, path, metricsPath);
            foreach (ImportError error in result.Errors)
                _error.WriteLine(FormattableString.Invariant($"Строка {error.LineNumber}: {error.Message}"));
            _output.WriteLine(FormattableString.Invariant($"Добавлено: {result.Added}; ошибок: {result.Errors.Count}."));
            return result.Errors.Count == 0 ? 0 : 1;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            _error.WriteLine($"Не удалось выполнить импорт: {ex.Message}");
            return 1;
        }
    }

    private void ShowHelp()
    {
        _output.WriteLine("Каталог файлов — вариант 5. Без аргументов открывается меню.");
        _output.WriteLine("--import путь [--metrics файл.json] — импорт и необязательные измерения.");
        _output.WriteLine("F \"имя\" yyyy.MM.dd размер_в_байтах");
        _output.WriteLine("D \"имя\" yyyy.MM.dd количество_элементов");
        _output.WriteLine("L \"имя\" yyyy.MM.dd \"путь назначения\"");
        _output.WriteLine("Тип F можно опустить. Старые даты dd.MM.yyyy также поддерживаются.");
    }
}
