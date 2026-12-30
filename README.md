
# SQL Server Backup Monitor

An open-source C# tool for monitoring SQL Server database backups.

## Features

- Connect to SQL Server.
- Monitor database backup history.
- Identify databases without backup history.
- Display the last full backup date.
- Simple command-line interface.

## Requirements

- .NET 8 SDK
- SQL Server
- Access to the msdb backup history.

## Configuration

Set the environment variable:

SQLSERVER_CONNECTION_STRING

Use a SQL Server account with permission to read backup history.

## Run

```bash
dotnet restore
dotnet run
```

## Security

Never commit passwords or production connection strings.

## License

MIT License
