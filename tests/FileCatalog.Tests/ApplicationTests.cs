using System.Globalization;
using System.Text.Json;
using FileCatalog.Cli;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FileCatalog.Tests;

[TestClass]
public sealed class ApplicationTests
{
    [TestMethod]
    public void EndOfInputTerminatesMenu()
    {
        using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);
        Assert.AreEqual(0, new CatalogApplication(input, output, error).Run([]));
    }

    [DataTestMethod]
    [DataRow("--help", 0)]
    [DataRow("--unknown", 2)]
    [DataRow("--import", 2)]
    public void CommandLineChecksArguments(string option, int expected)
    {
        using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);
        Assert.AreEqual(expected, new CatalogApplication(input, output, error).Run([option]));
    }

    [TestMethod]
    public void InvalidManualRecordAllowsNormalExit()
    {
        using var input = new StringReader("1\ninvalid\n1\nF \"a\" 2026.12.08 1\n2\n3\na\n2\n9\n0\n");
        using var output = new StringWriter(CultureInfo.InvariantCulture); using var error = new StringWriter(CultureInfo.InvariantCulture);
        Assert.AreEqual(0, new CatalogApplication(input, output, error).Run([]));
    }

    [TestMethod]
    public void InvalidManualRecordShowsError()
    {
        using var input = new StringReader("1\ninvalid\n1\nF \"a\" 2026.12.08 1\n2\n3\na\n2\n9\n0\n");
        using var output = new StringWriter(CultureInfo.InvariantCulture); using var error = new StringWriter(CultureInfo.InvariantCulture);
        new CatalogApplication(input, output, error).Run([]);
        StringAssert.Contains(output.ToString(), "Ошибка:");
    }

    [TestMethod]
    public void ValidRecordAfterInvalidInputIsAdded()
    {
        using var input = new StringReader("1\ninvalid\n1\nF \"a\" 2026.12.08 1\n2\n3\na\n2\n9\n0\n");
        using var output = new StringWriter(CultureInfo.InvariantCulture); using var error = new StringWriter(CultureInfo.InvariantCulture);
        new CatalogApplication(input, output, error).Run([]);
        StringAssert.Contains(output.ToString(), "Всего записей: 1");
    }

    [TestMethod]
    public void MenuCanRemoveAddedRecord()
    {
        using var input = new StringReader("1\ninvalid\n1\nF \"a\" 2026.12.08 1\n2\n3\na\n2\n9\n0\n");
        using var output = new StringWriter(CultureInfo.InvariantCulture); using var error = new StringWriter(CultureInfo.InvariantCulture);
        new CatalogApplication(input, output, error).Run([]);
        StringAssert.Contains(output.ToString(), "Всего записей: 0");
    }

    [TestMethod]
    public void UnknownMenuOptionShowsPrompt()
    {
        using var input = new StringReader("1\ninvalid\n1\nF \"a\" 2026.12.08 1\n2\n3\na\n2\n9\n0\n");
        using var output = new StringWriter(CultureInfo.InvariantCulture); using var error = new StringWriter(CultureInfo.InvariantCulture);
        new CatalogApplication(input, output, error).Run([]);
        StringAssert.Contains(output.ToString(), "Выберите пункт");
    }

    [TestMethod]
    public void MissingFileReturnsFailure()
    {
        using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);
        string missing = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        Assert.AreEqual(1, new CatalogApplication(input, output, error).Run(["--import", missing]));
    }

    [TestMethod]
    public void MissingFileShowsImportError()
    {
        using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);
        string missing = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        new CatalogApplication(input, output, error).Run(["--import", missing]);
        StringAssert.Contains(error.ToString(), "Не удалось выполнить импорт");
    }

    [TestMethod]
    public void FileImportReturnsSuccess()
    {
        string folder = Path.Combine(Path.GetTempPath(), "catalog-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string path = Path.Combine(folder, "input.txt"), metrics = Path.Combine(folder, "metrics.json");
            File.WriteAllText(path, "F \"a\" 2026.12.08 1\nD \"b\" 2026.12.08 0\n");
            using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
           Assert.AreEqual(0, new CatalogApplication(input, output, error).Run(["--import", path, "--metrics", metrics]));
        }
        finally { Directory.Delete(folder, recursive: true); }
    }

    [TestMethod]
    public void FileImportMetricsContainAddedCount()
    {
        string folder = Path.Combine(Path.GetTempPath(), "catalog-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string path = Path.Combine(folder, "input.txt"), metrics = Path.Combine(folder, "metrics.json");
            File.WriteAllText(path, "F \"a\" 2026.12.08 1\nD \"b\" 2026.12.08 0\n");
            using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            new CatalogApplication(input, output, error).Run(["--import", path, "--metrics", metrics]);
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(metrics));
           Assert.AreEqual(2, document.RootElement.GetProperty("Added").GetInt32());
        }
        finally { Directory.Delete(folder, recursive: true); }
    }

    [TestMethod]
    public void FileImportMetricsContainAllocatedBytes()
    {
        string folder = Path.Combine(Path.GetTempPath(), "catalog-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string path = Path.Combine(folder, "input.txt"), metrics = Path.Combine(folder, "metrics.json");
            File.WriteAllText(path, "F \"a\" 2026.12.08 1\nD \"b\" 2026.12.08 0\n");
            using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            new CatalogApplication(input, output, error).Run(["--import", path, "--metrics", metrics]);
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(metrics));
           Assert.IsTrue(document.RootElement.GetProperty("AllocatedBytes").GetInt64() > 0);
        }
        finally { Directory.Delete(folder, recursive: true); }
    }

    [TestMethod]
    public void FileImportReleasesInputFile()
    {
        string folder = Path.Combine(Path.GetTempPath(), "catalog-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string path = Path.Combine(folder, "input.txt"), metrics = Path.Combine(folder, "metrics.json");
            File.WriteAllText(path, "F \"a\" 2026.12.08 1\nD \"b\" 2026.12.08 0\n");
            using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            new CatalogApplication(input, output, error).Run(["--import", path, "--metrics", metrics]);
            using var exclusive = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
           Assert.IsTrue(exclusive.CanRead);
        }
        finally { Directory.Delete(folder, recursive: true); }
    }

    [TestMethod]
    public void ImportWithBadRowReturnsFailure()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "bad\nF \"a\" 2026.12.08 1\n");
            using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
           Assert.AreEqual(1, new CatalogApplication(input, output, error).Run(["--import", path]));
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void ImportWithBadRowReportsLineNumber()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "bad\nF \"a\" 2026.12.08 1\n");
            using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            new CatalogApplication(input, output, error).Run(["--import", path]);
            StringAssert.Contains(error.ToString(), "Строка 1:");
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void ImportWithBadRowContinuesToValidRecord()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "bad\nF \"a\" 2026.12.08 1\n");
            using var input = new StringReader(""); using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            new CatalogApplication(input, output, error).Run(["--import", path]);
            StringAssert.Contains(output.ToString(), "Добавлено: 1; ошибок: 1.");
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void EmptyImportPathAllowsNormalExit()
    {
        using var input = new StringReader("4\n\n0\n"); using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);
        Assert.AreEqual(0, new CatalogApplication(input, output, error).Run([]));
    }

    [TestMethod]
    public void EmptyImportPathShowsError()
    {
        using var input = new StringReader("4\n\n0\n"); using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);
        new CatalogApplication(input, output, error).Run([]);
        StringAssert.Contains(error.ToString(), "Не удалось выполнить импорт");
    }
}
