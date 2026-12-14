using FileCatalog.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FileCatalog.Tests;

[TestClass]
public sealed class RepositoryAndImportTests
{
    private static FileItem File(string name = "a") => new(name, new DateOnly(2026, 12, 8), 1);

    [TestMethod]
    public void RepositoryCountsAddedObjects()
    {
        var repository = new CatalogRepository();
        FileItem first = File(), second = File("b");
        repository.Add(first); repository.Add(second);
        Assert.AreEqual(2, repository.Count);
    }

    [TestMethod]
    public void RepositoryKeepsFirstObject()
    {
        var repository = new CatalogRepository();
        FileItem first = File(), second = File("b");
        repository.Add(first); repository.Add(second);
        Assert.AreSame(first, repository.GetAll()[0]);
    }

    [TestMethod]
    public void RepositoryKeepsSecondObject()
    {
        var repository = new CatalogRepository();
        FileItem first = File(), second = File("b");
        repository.Add(first); repository.Add(second);
        Assert.AreSame(second, repository.GetAll()[1]);
    }

    [TestMethod]
    public void NullCannotEnterRepository() =>
        Assert.ThrowsException<ArgumentNullException>(() => new CatalogRepository().Add(null!));

    [TestMethod]
    public void RemovalRemovesAllMatchingDuplicates()
    {
        var repository = new CatalogRepository();
        repository.Add(File("a")); repository.Add(File("a")); repository.Add(File("A"));
        Assert.AreEqual(2, repository.RemoveByName("a"));
    }

    [TestMethod]
    public void RemovalOfMissingNameReturnsZero()
    {
        var repository = new CatalogRepository();
        repository.Add(File("a")); repository.Add(File("a")); repository.Add(File("A"));
        repository.RemoveByName("a");
        Assert.AreEqual(0, repository.RemoveByName("missing"));
    }

    [TestMethod]
    public void RemovalPreservesDifferentCaseName()
    {
        var repository = new CatalogRepository();
        repository.Add(File("a")); repository.Add(File("a")); repository.Add(File("A"));
        repository.RemoveByName("a");
        Assert.AreEqual("A", repository.GetAll()[0].Name);
    }

    [TestMethod]
    public void ReadOnlyViewRejectsModification()
    {
        var repository = new CatalogRepository(); repository.Add(File());
        IReadOnlyList<CatalogItem> view = repository.GetAll();
        Assert.ThrowsException<NotSupportedException>(() => ((IList<CatalogItem>)view).Add(File()));
    }

    [TestMethod]
    public void ReadOnlyViewReflectsClear()
    {
        var repository = new CatalogRepository(); repository.Add(File());
        IReadOnlyList<CatalogItem> view = repository.GetAll();
        repository.Clear(); Assert.AreEqual(0, view.Count);
    }

    [TestMethod]
    public void ImportReportsAddedCount()
    {
        using var input = new StringReader("F \"a\" 2026.12.08 1\nwrong\n\nD \"b\" 2026.12.08 0\n");
        var repository = new CatalogRepository();
        ImportResult result = new CatalogImporter(new ItemParser()).Import(input, repository);
        Assert.AreEqual(2, result.Added);
    }

    [TestMethod]
    public void ImportStoresValidRecords()
    {
        using var input = new StringReader("F \"a\" 2026.12.08 1\nwrong\n\nD \"b\" 2026.12.08 0\n");
        var repository = new CatalogRepository();
        ImportResult result = new CatalogImporter(new ItemParser()).Import(input, repository);
        Assert.AreEqual(2, repository.Count);
    }

    [TestMethod]
    public void ImportReportsOriginalErrorLineNumbers()
    {
        using var input = new StringReader("F \"a\" 2026.12.08 1\nwrong\n\nD \"b\" 2026.12.08 0\n");
        var repository = new CatalogRepository();
        ImportResult result = new CatalogImporter(new ItemParser()).Import(input, repository);
        CollectionAssert.AreEqual(new[] { 2, 3 }, result.Errors.Select(error => error.LineNumber).ToArray());
    }

    [TestMethod]
    public void EmptyInputAddsNoRecords()
    {
        using var reader = new StringReader("");
        ImportResult result = new CatalogImporter(new ItemParser()).Import(reader, new CatalogRepository());
        Assert.AreEqual(0, result.Added);
    }

    [TestMethod]
    public void EmptyInputHasNoErrors()
    {
        using var reader = new StringReader("");
        ImportResult result = new CatalogImporter(new ItemParser()).Import(reader, new CatalogRepository());
        Assert.AreEqual(0, result.Errors.Count);
    }

    [TestMethod]
    public void ImportDoesNotDisposeCallerOwnedReader()
    {
        using var reader = new StringReader("F \"a\" 2026.12.08 1");
        new CatalogImporter(new ItemParser()).Import(reader, new CatalogRepository());
        Assert.IsNull(reader.ReadLine());
    }

    [TestMethod]
    public void ImporterRejectsNullParser()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new CatalogImporter(null!));
        var importer = new CatalogImporter(new ItemParser());
        using var reader = new StringReader("");
    }

    [TestMethod]
    public void ImportRejectsNullReader()
    {
        var importer = new CatalogImporter(new ItemParser());
        Assert.ThrowsException<ArgumentNullException>(() => importer.Import(null!, new CatalogRepository()));
        using var reader = new StringReader("");
    }

    [TestMethod]
    public void ImportRejectsNullRepository()
    {
        var importer = new CatalogImporter(new ItemParser());
        using var reader = new StringReader("");
        Assert.ThrowsException<ArgumentNullException>(() => importer.Import(reader, null!));
    }

    [TestMethod]
    public void FileRejectsBlankName()
    {
        DateOnly date = new(2026, 12, 8);
        Assert.ThrowsException<ArgumentException>(() => new FileItem(" ", date, 1));
    }

    [TestMethod]
    public void FileRejectsQuoteInName()
    {
        DateOnly date = new(2026, 12, 8);
        Assert.ThrowsException<ArgumentException>(() => new FileItem("a\"b", date, 1));
    }

    [TestMethod]
    public void FileRejectsNegativeSize()
    {
        DateOnly date = new(2026, 12, 8);
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new FileItem("a", date, -1));
    }

    [TestMethod]
    public void FolderRejectsNegativeCount()
    {
        DateOnly date = new(2026, 12, 8);
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new FolderItem("a", date, -1));
    }

    [TestMethod]
    public void ShortcutRejectsBlankTarget()
    {
        DateOnly date = new(2026, 12, 8);
        Assert.ThrowsException<ArgumentException>(() => new ShortcutItem("a", date, " "));
    }
}
