using System.Collections.ObjectModel;

namespace FileCatalog.Core;

public sealed class CatalogRepository
{
    private readonly List<CatalogItem> _items = [];
    private readonly ReadOnlyCollection<CatalogItem> _view;

    public CatalogRepository() => _view = _items.AsReadOnly();
    public int Count => _items.Count;
    public void Add(CatalogItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    public IReadOnlyList<CatalogItem> GetAll() => _view;
    public int RemoveByName(string name) => _items.RemoveAll(item => string.Equals(item.Name, name, StringComparison.Ordinal));
    public void Clear() => _items.Clear();
}
