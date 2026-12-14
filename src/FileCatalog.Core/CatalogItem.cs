using System.Globalization;

namespace FileCatalog.Core;

public abstract class CatalogItem
{
    public string Name { get; }
    public DateOnly CreatedOn { get; }

    protected CatalogItem(string name, DateOnly createdOn)
    {
        Name = ValidateText(name, nameof(name));
        CreatedOn = createdOn;
    }

    public abstract string ToRecord();

    public override string ToString() => ToRecord();

    protected string RecordPrefix(string kind) =>
        $"{kind} \"{Name}\" {CreatedOn.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture)}";

    internal static string ValidateText(string value, string parameter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameter);
        if (value.Contains('"') || value.Contains('\r') || value.Contains('\n'))
            throw new ArgumentException("Текст не должен содержать кавычки или перевод строки.", parameter);
        return value.Trim();
    }
}
