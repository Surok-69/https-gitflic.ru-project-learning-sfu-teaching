using System.Globalization;

namespace FileCatalog.Core;

public sealed class FolderItem : CatalogItem
{
    public int ItemCount { get; }

    public FolderItem(string name, DateOnly createdOn, int itemCount) : base(name, createdOn)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(itemCount);
        ItemCount = itemCount;
    }

    public override string ToRecord() =>
        $"{RecordPrefix("D")} {ItemCount.ToString(CultureInfo.InvariantCulture)}";
}
