# Лабораторная работа № 5. Каталог файлов

Автор: **Сурков Н. Е.**

Дисциплина: «Проектирование информационных систем». Вариант 5 — файлы: название, дата создания и размер в байтах.

## Что делает программа

Программа хранит описания файлов, папок и ярлыков. Можно добавлять записи, просматривать список, удалять записи по имени и загружать данные из текстового файла. Список хранится в памяти до выхода из программы.

Примеры записей:

```text
F "отчёт.txt" 2026.12.08 2048
D "Документы" 2026.12.08 25
L "Ссылка" 2026.12.08 "/Users/Shared/Documents"
```

`F` — файл и его размер, `D` — папка и количество элементов, `L` — ярлык и путь назначения. Текстовые поля записываются в кавычках, дата — в формате `yyyy.MM.dd`.

## Сборка и запуск в VS Code

Нужны VS Code и [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0). Для Mac с Apple Silicon выбрать Arm64, для Intel — x64. Для работы с C# в редакторе рекомендуется расширение C# Dev Kit от Microsoft.

Открыть папку проекта через **File → Open Folder**, затем **Terminal → New Terminal**. Все команды выполнять в папке с `FileCatalog.sln`.

```sh
dotnet restore FileCatalog.sln
dotnet build FileCatalog.sln
dotnet run --project src/FileCatalog.Cli
```

Для первой загрузки пакетов нужен интернет.

В меню: **1** — добавить, **2** — показать, **3** — удалить, **4** — загрузить файл, **0** — выйти. Для загрузки примеров выбрать 4 и ввести `examples/items.txt`.

## Release-сборка

```sh
dotnet build FileCatalog.sln -c Release
dotnet run --project src/FileCatalog.Cli -c Release --no-build
```

Готовый релиз для Mac с Apple Silicon, запускаемый без .NET SDK:

```sh
dotnet publish src/FileCatalog.Cli -c Release -r osx-arm64 --self-contained true -o artifacts/release/osx-arm64
./artifacts/release/osx-arm64/FileCatalog.Cli
```

Для Intel заменить `osx-arm64` на `osx-x64`. Передавать готовую программу нужно всей папкой релиза.

## Запуск тестов

Отдельный проект MSTest: `tests/FileCatalog.Tests/FileCatalog.Tests.csproj`.

```sh
dotnet test FileCatalog.sln -c Release
```

В VS Code тесты также запускаются кнопкой **Run Tests** в панели **Testing**. Проверяются разбор записей, неверные данные, хранение объектов, импорт и меню.

## Профилирование

[Последние результаты и flame graph](profiling/2026-12-13/README.md).
