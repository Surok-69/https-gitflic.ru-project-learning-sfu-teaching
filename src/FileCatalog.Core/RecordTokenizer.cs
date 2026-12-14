namespace FileCatalog.Core;

internal readonly record struct RecordToken(string Value, bool IsQuoted);

internal static class RecordTokenizer
{
    internal static List<RecordToken> Read(string line)
    {
        var tokens = new List<RecordToken>(4);
        int position = 0;
        while (position < line.Length)
        {
            if (char.IsWhiteSpace(line[position])) { position++; continue; }
            tokens.Add(ReadToken(line, ref position));
            if (position < line.Length && !char.IsWhiteSpace(line[position]))
                throw new ItemFormatException("Между полями нужен пробел.");
        }
        return tokens;
    }

    private static RecordToken ReadToken(string line, ref int position)
    {
        bool quoted = line[position] == '"';
        if (quoted) position++;
        int start = position;
        while (position < line.Length && (quoted ? line[position] != '"' : !char.IsWhiteSpace(line[position])))
            position++;
        if (quoted && position == line.Length)
            throw new ItemFormatException("Не закрыта кавычка.");
        string value = line[start..position];
        if (quoted) position++;
        return new RecordToken(value, quoted);
    }
}
