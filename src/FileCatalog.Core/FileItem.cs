using System.Globalization;

namespace FileCatalog.Core;

public sealed class FileItem : CatalogItem
{
    public long SizeBytes { get; }

    public FileItem(string name, DateOnly createdOn, long sizeBytes) : base(name, createdOn)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sizeBytes);
        SizeBytes = sizeBytes;
    }

    public override string ToRecord() =>
        $"{RecordPrefix("F")} {SizeBytes.ToString(CultureInfo.InvariantCulture)}";
}
