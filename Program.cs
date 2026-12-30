
using Microsoft.Data.SqlClient;

var connectionString =
    Environment.GetEnvironmentVariable("SQLSERVER_CONNECTION_STRING");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Please configure SQLSERVER_CONNECTION_STRING.");
    return;
}

const string query = @"
SELECT
    d.name AS DatabaseName,
    MAX(b.backup_finish_date) AS LastFullBackup
FROM sys.databases d
LEFT JOIN msdb.dbo.backupset b
    ON b.database_name = d.name
    AND b.type = 'D'
WHERE d.database_id > 4
GROUP BY d.name
ORDER BY d.name;";

try
{
    using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();

    using var command = new SqlCommand(query, connection);
    using var reader = await command.ExecuteReaderAsync();

    Console.WriteLine("SQL SERVER BACKUP REPORT");
    Console.WriteLine("------------------------");

    while (await reader.ReadAsync())
    {
        string database = reader.GetString(0);

        string backup = reader.IsDBNull(1)
            ? "Never"
            : reader.GetDateTime(1).ToString("yyyy-MM-dd HH:mm");

        Console.WriteLine($"{database} | {backup}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
