namespace FileCatalog.Core;

public interface IItemParser
{
    CatalogItem Parse(string? line);
}
