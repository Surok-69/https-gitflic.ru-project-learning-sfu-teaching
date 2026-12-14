using System.Globalization;
using FileCatalog.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FileCatalog.Tests;

[TestClass]
public sealed class ParserTests
{
    private readonly ItemParser _parser = new();

    [DataTestMethod]
    [DataRow("F \"отчёт.txt\" 2026.12.08 42", typeof(FileItem))]
    [DataRow("\"без префикса.txt\" 2026.12.08 0", typeof(FileItem))]
    [DataRow("f \" пробелы в имени \" 2024.02.29 1", typeof(FileItem))]
    [DataRow("\tD\t\"папка\"\t2026.12.08\t5  ", typeof(FolderItem))]
    [DataRow("L \"ярлык\" 2026.12.08 \"/Users/Shared/My Documents\"", typeof(ShortcutItem))]
    [DataRow("F \"старый.txt\" 08.12.2026 512", typeof(FileItem))]
    [DataRow("F \"zero\" 0001.01.01 0", typeof(FileItem))]
    [DataRow("F \"max\" 9999.12.31 9223372036854775807", typeof(FileItem))]
    [DataRow("D \"max\" 2026.12.08 2147483647", typeof(FolderItem))]
    public void CorrectRecordsCreateExpectedType(string line, Type expected)
    {
        CatalogItem item = _parser.Parse(line);
        Assert.IsInstanceOfType(item, expected);
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  \t")]
    [DataRow("F")]
    [DataRow("X \"a\" 2026.12.08 1")]
    [DataRow("F a 2026.12.08 1")]
    [DataRow("F \"\" 2026.12.08 1")]
    [DataRow("F \"  \" 2026.12.08 1")]
    [DataRow("F \"not closed 2026.12.08 1")]
    [DataRow("F \"a\"2026.12.08 1")]
    [DataRow("F \"a\" 2026.12.08")]
    [DataRow("F \"a\" 2026.12.08 1 extra")]
    [DataRow("F \"a\" 2026.12.08 1 \"ignored\"")]
    [DataRow("F \"a\" 2023.02.29 1")]
    [DataRow("F \"a\" 2026.13.01 1")]
    [DataRow("F \"a\" 2026.12.32 1")]
    [DataRow("F \"a\" 0000.01.01 1")]
    [DataRow("F \"a\" \"2026.12.08\" 1")]
    [DataRow("F \"a\" 2026/12/08 1")]
    [DataRow("F \"a\" 2026.12.08 -1")]
    [DataRow("F \"a\" 2026.12.08 +1")]
    [DataRow("F \"a\" 2026.12.08 1.5")]
    [DataRow("F \"a\" 2026.12.08 abc")]
    [DataRow("F \"a\" 2026.12.08 9223372036854775808")]
    [DataRow("F \"a\" 2026.12.08 \"1\"")]
    [DataRow("D \"a\" 2026.12.08 -1")]
    [DataRow("D \"a\" 2026.12.08 2147483648")]
    [DataRow("L \"a\" 2026.12.08 path")]
    [DataRow("L \"a\" 2026.12.08 \"\"")]
    [DataRow("L \"a\" 2026.12.08 \"path")]
    [DataRow("F \"a\nb\" 2026.12.08 1")]
    public void InvalidRecordsProduceDomainError(string? line) =>
        Assert.ThrowsException<ItemFormatException>(() => _parser.Parse(line));

    [TestMethod]
    public void ParserTrimsFileName()
    {
        var item = (FileItem)_parser.Parse("F \" большой файл \" 2024.02.29 4294967296");
        Assert.AreEqual("большой файл", item.Name);
    }

    [TestMethod]
    public void ParserPreservesFileDate()
    {
        var item = (FileItem)_parser.Parse("F \" большой файл \" 2024.02.29 4294967296");
        Assert.AreEqual(new DateOnly(2024, 2, 29), item.CreatedOn);
    }

    [TestMethod]
    public void ParserSupportsLargeFileSize()
    {
        var item = (FileItem)_parser.Parse("F \" большой файл \" 2024.02.29 4294967296");
        Assert.AreEqual(4294967296L, item.SizeBytes);
    }

    [TestMethod]
    public void ParserPreservesShortcutTarget()
    {
        var item = (ShortcutItem)_parser.Parse("L \"ярлык\" 2026.12.08 \"C:\\Users\\Public\\My Documents\"");
        Assert.AreEqual("C:\\Users\\Public\\My Documents", item.Target);
    }

    [DataTestMethod]
    [DataRow("F \"а.txt\" 2026.12.08 12")]
    [DataRow("D \"каталог\" 2026.12.08 3")]
    [DataRow("L \"ссылка\" 2026.12.08 \"/tmp/my path\"")]
    public void SerializationCanBeParsedBack(string line) =>
        Assert.AreEqual(line, _parser.Parse(_parser.Parse(line).ToRecord()).ToRecord());

    [DataTestMethod]
    [DataRow("ru-RU")]
    [DataRow("en-US")]
    [DataRow("tr-TR")]
    [DataRow("ar-SA")]
    public void TechnicalFormatDoesNotDependOnSystemCulture(string culture)
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            Assert.AreEqual("F \"a\" 2026.12.08 1024", _parser.Parse("f \"a\" 2026.12.08 1024").ToRecord());
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }
}
