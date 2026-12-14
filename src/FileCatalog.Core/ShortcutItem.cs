namespace FileCatalog.Core;

public sealed class ShortcutItem : CatalogItem
{
    public string Target { get; }

    public ShortcutItem(string name, DateOnly createdOn, string target) : base(name, createdOn)
    {
        Target = ValidateText(target, nameof(target));
    }

    public override string ToRecord() => $"{RecordPrefix("L")} \"{Target}\"";
}
