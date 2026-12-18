using Npgsql;

namespace TaskManagement.Data;

public static class DatabaseConnectionString
{
    public const string EnvironmentVariableName = "ConnectionStrings__Default";

    public static string Load(string contentRootPath)
    {
        var envFilePath = Path.Combine(contentRootPath, ".env");
        var source = File.Exists(envFilePath)
            ? $"the .env file at {envFilePath}"
            : $"the {EnvironmentVariableName} environment variable";
        var connectionString = File.Exists(envFilePath)
            ? DotEnvConfiguration.Read(envFilePath).GetValueOrDefault("ConnectionStrings:Default")
            : Environment.GetEnvironmentVariable(EnvironmentVariableName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Set {EnvironmentVariableName} in {source} to connect to PostgreSQL.");
        }

        try
        {
            _ = new NpgsqlConnectionStringBuilder(connectionString);
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException(
                $"The connection string in {source} has invalid PostgreSQL connection-string syntax.");
        }

        return connectionString;
    }
}
