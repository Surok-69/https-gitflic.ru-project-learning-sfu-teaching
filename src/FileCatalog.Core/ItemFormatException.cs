namespace FileCatalog.Core;

public sealed class ItemFormatException : FormatException
{
    public ItemFormatException() : base("Неверный формат записи.") { }
    public ItemFormatException(string message) : base(message) { }
    public ItemFormatException(string message, Exception innerException) : base(message, innerException) { }
}
