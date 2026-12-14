using FileCatalog.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FileCatalog.Tests;

[TestClass]
public sealed class RepositoryAndImportTests
{
    private static FileItem File(string name = "a") => new(name, new DateOnly(2026, 12, 8), 1);

    [TestMethod]
    public void RepositoryStoresObjectsInInsertionOrder()
    {
        var repository = new CatalogRepository();
        FileItem first = File(), second = File("b");
        repository.Add(first); repository.Add(second);
        Assert.AreEqual(2, repository.Count);
        Assert.AreSame(first, repository.GetAll()[0]);
        Assert.AreSame(second, repository.GetAll()[1]);
    }

    [TestMethod]
    public void NullCannotEnterRepository() =>
        Assert.ThrowsException<ArgumentNullException>(() => new CatalogRepository().Add(null!));

    [TestMethod]
    public void RemovalIsExactAndRemovesAllDuplicates()
    {
        var repository = new CatalogRepository();
        repository.Add(File("a")); repository.Add(File("a")); repository.Add(File("A"));
        Assert.AreEqual(2, repository.RemoveByName("a"));
        Assert.AreEqual(0, repository.RemoveByName("missing"));
        Assert.AreEqual("A", repository.GetAll()[0].Name);
    }

    [TestMethod]
    public void ReadOnlyViewCannotModifyStorageAndReflectsClear()
    {
        var repository = new CatalogRepository(); repository.Add(File());
        IReadOnlyList<CatalogItem> view = repository.GetAll();
        Assert.ThrowsException<NotSupportedException>(() => ((IList<CatalogItem>)view).Add(File()));
        repository.Clear(); Assert.AreEqual(0, view.Count);
    }

    [TestMethod]
    public void ImportKeepsValidRecordsAndReportsOriginalLineNumbers()
    {
        using var input = new StringReader("F \"a\" 2026.12.08 1\nwrong\n\nD \"b\" 2026.12.08 0\n");
        var repository = new CatalogRepository();
        ImportResult result = new CatalogImporter(new ItemParser()).Import(input, repository);
        Assert.AreEqual(2, result.Added); Assert.AreEqual(2, repository.Count);
        CollectionAssert.AreEqual(new[] { 2, 3 }, result.Errors.Select(error => error.LineNumber).ToArray());
    }

    [TestMethod]
    public void EmptyInputHasNoErrors()
    {
        using var reader = new StringReader("");
        ImportResult result = new CatalogImporter(new ItemParser()).Import(reader, new CatalogRepository());
        Assert.AreEqual(0, result.Added); Assert.AreEqual(0, result.Errors.Count);
    }

    [TestMethod]
    public void ImportDoesNotDisposeCallerOwnedReader()
    {
        using var reader = new StringReader("F \"a\" 2026.12.08 1");
        new CatalogImporter(new ItemParser()).Import(reader, new CatalogRepository());
        Assert.IsNull(reader.ReadLine());
    }

    [TestMethod]
    public void ImportValidatesDependencies()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new CatalogImporter(null!));
        var importer = new CatalogImporter(new ItemParser());
        Assert.ThrowsException<ArgumentNullException>(() => importer.Import(null!, new CatalogRepository()));
        using var reader = new StringReader("");
        Assert.ThrowsException<ArgumentNullException>(() => importer.Import(reader, null!));
    }

    [TestMethod]
    public void DomainObjectsRejectInvalidConstruction()
    {
        DateOnly date = new(2026, 12, 8);
        Assert.ThrowsException<ArgumentException>(() => new FileItem(" ", date, 1));
        Assert.ThrowsException<ArgumentException>(() => new FileItem("a\"b", date, 1));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new FileItem("a", date, -1));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new FolderItem("a", date, -1));
        Assert.ThrowsException<ArgumentException>(() => new ShortcutItem("a", date, " "));
    }
}
