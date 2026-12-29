# SQL Workbench

A lightweight Windows desktop SQL editor built with C# and WPF on .NET 10. Connect to DuckDB or MySQL, write and execute SQL queries, inspect results, and save SQL scripts in a simple desktop interface.

## Features

- **DuckDB Support** – Connect to existing or create new DuckDB database files.
- **MySQL Support** – Connect to local or remote MySQL databases.
- **SQL Editor** – Write and edit SQL queries with line numbering.
- **Multiple Query Tabs** – Work with multiple SQL scripts simultaneously.
- **Execute Selected SQL** – Select a portion of SQL and execute it using `Shift + Enter`.
- **Results Grid** – View query results in a tabular DataGrid.
- **Error Reporting** – Display database connection and SQL execution errors.
- **SQL File Support** – Save queries as `.sql` files.
- **Resizable Interface** – Adjust the SQL editor and results panel.
- **Single-File Publishing** – Publish as a Windows executable without bundling the .NET runtime.

## Screenshots

Add application screenshots here.

```text
screenshots/
├── main-window.png
├── duckdb-results.png
```

![Image description](screenshots/main-window.png)
![Image description](screenshots/duckdb-results.png)


## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application development |
| .NET 10 | Runtime and framework |
| WPF | Windows desktop UI |
| AvalonEdit | SQL editor |
| DuckDB.NET | DuckDB connectivity |
| MySqlConnector | MySQL connectivity |

## Requirements

- Windows 10 or Windows 11 (x64).
- .NET 10 SDK for development.
- .NET 10 Desktop Runtime for framework-dependent deployment.
- MySQL Server for MySQL connections.
- DuckDB is included through its NuGet provider.

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/genbadar/SqlWorkbench.git
cd SqlWorkbench
```

### 2. Restore dependencies

```powershell
dotnet restore
```

### 3. Build

```powershell
dotnet build
```

### 4. Run

```powershell
dotnet run
```

## Database Connections

### DuckDB

1. Select `DuckDB` from the database dropdown.
2. Enter a database file path.
3. Click **Connect**.
4. If the database file does not exist, it will be created automatically.

Example:

```text
D:\Databases\analytics.db
```

### MySQL

1. Select `MySQL`.
2. Enter your MySQL connection string.
3. Click **Connect**.

Example:

```text
Server=localhost;
Port=3306;
Database=analytics;
User ID=root;
Password=your_password;
```

Replace the connection details with your own database credentials.

## Using the SQL Editor

1. Connect to a database.
2. Create a new query tab or use the default tab.
3. Write your SQL query.
4. Select the SQL statement you want to execute.
5. Press `Shift + Enter` or click **Execute**.
6. Inspect the returned data in the results grid.

### Example SQL

```sql
CREATE TABLE sales (
    id INTEGER,
    product VARCHAR(100),
    revenue DECIMAL(10,2)
);

INSERT INTO sales VALUES
(1, 'Laptop', 1200),
(2, 'Phone', 800),
(3, 'Tablet', 500);

SELECT * FROM sales;
```

## Keyboard Shortcuts

| Shortcut | Action |
|---|---|
| Shift + Enter | Execute selected SQL |
| Ctrl + S | Save current SQL query |

## Publishing

Publish a single-file Windows x64 executable without embedding the .NET runtime:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false
```

Published files:

```text
bin/Release/net10.0-windows/win-x64/publish/
```

The target computer must have the .NET 10 Desktop Runtime installed.

Native libraries may be extracted to temporary storage when the application starts.

## Project Structure

```text
SqlWorkbench/
│
├── Assets/
│   └── sqlworkbench.ico
│
├── App.xaml
├── App.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
│
└── SqlWorkbench.csproj
```

## Current Development Status

SQL Workbench is an actively developing project.

The initial version provides database connections, SQL editing, query execution, result display, and SQL file saving.

Planned improvements:

- Database and schema explorer.
- Table and column browsing.
- SQL syntax highlighting.
- Query history.
- Open existing SQL files.
- CSV and Excel export.
- Query execution cancellation.
- Improved connection management.
- Secure credential storage.

## Contributions

Suggestions, bug reports, and contributions are welcome.

Feel free to open an issue or submit a pull request.

## License

Choose and add an open-source license before distributing the project. For example, MIT License.

---

**SQL Workbench** — A simple SQL workspace for DuckDB and MySQL.
