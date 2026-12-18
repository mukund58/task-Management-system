namespace TaskManagement.Data;

public static class DotEnvConfiguration
{
    public static Dictionary<string, string?> Read(string path)
    {
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        var lineNumber = 0;

        foreach (var sourceLine in File.ReadLines(path))
        {
            lineNumber++;
            var line = sourceLine.Trim();

            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            if (line.StartsWith("export ", StringComparison.Ordinal))
            {
                line = line["export ".Length..].TrimStart();
            }

            var separator = line.IndexOf('=');
            if (separator <= 0)
            {
                throw new InvalidDataException(
                    $"Invalid .env entry on line {lineNumber}. Expected KEY=VALUE.");
            }

            var key = line[..separator].Trim();
            var value = line[(separator + 1)..].Trim();
            if (value.Length > 0 && value[0] is '"' or '\'')
            {
                if (value.Length < 2 || value[^1] != value[0])
                {
                    throw new InvalidDataException(
                        $"Unclosed quoted value for {key} on line {lineNumber}.");
                }

                value = value[1..^1];
            }

            if (value.Length > 0)
            {
                values[key.Replace("__", ":", StringComparison.Ordinal)] = value;
            }
        }

        return values;
    }
}
