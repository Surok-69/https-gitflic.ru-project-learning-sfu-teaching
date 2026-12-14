using System.Globalization;

namespace FileCatalog.Core;

public sealed class ItemParser : IItemParser
{
    private static readonly string[] SupportedDateFormats = ["yyyy.MM.dd", "dd.MM.yyyy"];

    public CatalogItem Parse(string? line)
    {
        if (string.IsNullOrWhiteSpace(line)) throw new ItemFormatException("Строка пустая.");
        List<RecordToken> tokens = RecordTokenizer.Read(line);
        bool implicitFile = tokens.Count > 0 && tokens[0].IsQuoted;
        string kind = implicitFile ? "F" : ReadKind(tokens);
        int first = implicitFile ? 0 : 1;
        if (tokens.Count != first + 3) throw new ItemFormatException("Нужны имя, дата и значение; лишние поля запрещены.");
        return Create(kind, ReadText(tokens[first], "имя"), ReadDate(tokens[first + 1]), tokens[first + 2]);
    }

    private static string ReadKind(List<RecordToken> tokens)
    {
        if (tokens.Count == 0) throw new ItemFormatException("Не указан тип объекта.");
        string kind = tokens[0].Value.ToUpperInvariant();
        if (kind is not ("F" or "D" or "L")) throw new ItemFormatException("Тип должен быть F, D или L.");
        return kind;
    }

    private static string ReadText(RecordToken token, string field)
    {
        if (!token.IsQuoted || string.IsNullOrWhiteSpace(token.Value))
            throw new ItemFormatException($"Поле «{field}» должно быть непустой строкой в кавычках.");
        if (token.Value.Contains('\r') || token.Value.Contains('\n'))
            throw new ItemFormatException("Внутри поля запрещён перевод строки.");
        return token.Value.Trim();
    }

    private static DateOnly ReadDate(RecordToken token)
    {
        if (token.IsQuoted || !DateOnly.TryParseExact(token.Value, SupportedDateFormats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateOnly date))
        {
            throw new ItemFormatException("Неверная дата. Пример: 2026.12.07.");
        }
        return date;
    }

    private static CatalogItem Create(string kind, string name, DateOnly date, RecordToken value) => kind switch
    {
        "F" => new FileItem(name, date, ReadNumber(value, long.MaxValue)),
        "D" => new FolderItem(name, date, (int)ReadNumber(value, int.MaxValue)),
        _ => new ShortcutItem(name, date, ReadText(value, "путь назначения"))
    };

    private static long ReadNumber(RecordToken token, long maximum)
    {
        if (token.IsQuoted || !long.TryParse(token.Value, NumberStyles.None, CultureInfo.InvariantCulture, out long number)
            || number > maximum)
        {
            throw new ItemFormatException($"Нужно целое число от 0 до {maximum.ToString(CultureInfo.InvariantCulture)}.");
        }
        return number;
    }
}
