using System.Text;

namespace FileCatalog.Core;

public sealed record ImportError(int LineNumber, string Message);

public sealed record ImportResult(int Added, IReadOnlyList<ImportError> Errors);

public sealed class CatalogImporter
{
    private readonly IItemParser _parser;
    public CatalogImporter(IItemParser parser)
    {
        ArgumentNullException.ThrowIfNull(parser);
        _parser = parser;
    }

    public ImportResult ImportFile(string path, CatalogRepository repository)
    {
        using var reader = new StreamReader(path, Encoding.UTF8, detectEncodingFromByteOrderMarks: true,
            bufferSize: 64 * 1024);
        return Import(reader, repository);
    }

    public ImportResult Import(TextReader reader, CatalogRepository repository)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(repository);
        var errors = new List<ImportError>();
        int added = 0, number = 0;
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            number++;
            try { repository.Add(_parser.Parse(line)); added++; }
            catch (ItemFormatException ex) { errors.Add(new ImportError(number, ex.Message)); }
        }
        return new ImportResult(added, errors.AsReadOnly());
    }
}
