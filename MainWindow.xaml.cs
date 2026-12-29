using System;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using AvalonEditor = ICSharpCode.AvalonEdit.TextEditor;
using DuckDB.NET.Data;
using MySqlConnector;

namespace SqlWorkbench;

public partial class MainWindow : Window
{
    private DbConnection? _connection;

    private enum DatabaseKind
    {
        DuckDB,
        MySQL
    }

    private DatabaseKind _databaseKind = DatabaseKind.DuckDB;

    private class QueryTabState
    {
        public required TabItem Tab { get; init; }
        public required AvalonEditor Editor { get; init; }
        public required DataGrid Results { get; init; }
        public string? FilePath { get; set; }
    }

    public MainWindow()
    {
        InitializeComponent();

        var initialState = new QueryTabState
        {
            Tab = QueryTabs.Items
                .OfType<TabItem>()
                .First(),

            Editor = SqlEditor,
            Results = ResultsGrid
        };

        initialState.Tab.Tag = initialState;

        SqlEditor.Text =
            "-- Welcome to SQL Workbench\n" +
            "-- Connect to DuckDB or MySQL first.\n\n" +
            "MySQL DB connection: Server=localhost;Port=3306;User ID=root;Password=test;" +
            "DuckDB DB Connection: D:\\projects\\Duck_DBases\\sales.db" + 
            "SELECT 'Hello SQL Workbench' AS message;\n";
    }

    private QueryTabState? CurrentTab =>
        (QueryTabs.SelectedItem as TabItem)?.Tag
            as QueryTabState;

    // ---------------------------------------
    // DATABASE CONNECTION
    // ---------------------------------------

    private DbConnection CreateConnection()
    {
        string value = ConnectionText.Text.Trim();

        if (string.IsNullOrWhiteSpace(value))
            throw new Exception("Please enter a database path or connection string.");

        if (DatabaseType.SelectedIndex == 0)
        {
            _databaseKind = DatabaseKind.DuckDB;

            string path = Path.GetFullPath(value);

            string? directory = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            return new DuckDBConnection(
                $"Data Source={path}");
        }

        _databaseKind = DatabaseKind.MySQL;

        return new MySqlConnection(value);
    }

    private async void Connect_Click(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            StatusText.Text = "Connecting...";

            if (_connection != null)
            {
                await _connection.DisposeAsync();
                _connection = null;
            }

            _connection = CreateConnection();

            await _connection.OpenAsync();

            StatusText.Text =
                $"Connected successfully: {_databaseKind}";
        }
        catch (Exception ex)
        {
            _connection = null;

            StatusText.Text = "Connection failed.";

            ShowError("Database connection failed", ex);
        }
    }

    // ---------------------------------------
    // BROWSE DUCKDB FILE
    // ---------------------------------------

    private void Browse_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (DatabaseType.SelectedIndex != 0)
        {
            MessageBox.Show(
                "Browse is available for DuckDB database files. " +
                "For MySQL, enter a connection string.",
                "Database selection");

            return;
        }

        var dialog = new OpenFileDialog
        {
            Filter =
                "DuckDB Database (*.db;*.duckdb)|*.db;*.duckdb|" +
                "All Files (*.*)|*.*",

            CheckFileExists = false,
            Title = "Select DuckDB database"
        };

        if (dialog.ShowDialog() == true)
        {
            ConnectionText.Text = dialog.FileName;
        }
    }

    // ---------------------------------------
    // CREATE NEW QUERY TAB
    // ---------------------------------------

    private void NewTab_Click(
        object sender,
        RoutedEventArgs e)
    {
        int number = QueryTabs.Items.Count + 1;

        var editor = new AvalonEditor
        {
            ShowLineNumbers = true,
            FontFamily = new FontFamily("Consolas"),
            FontSize = 14,
            WordWrap = false,
            Background = new SolidColorBrush(
                Color.FromRgb(30, 30, 30)),
            Foreground = new SolidColorBrush(
                Color.FromRgb(212, 212, 212)),
            LineNumbersForeground =
                new SolidColorBrush(
                    Color.FromRgb(133, 133, 133)),
            Padding = new Thickness(8)
        };

        editor.Text =
            $"-- Query {number}\n\n";

        editor.PreviewKeyDown += Editor_PreviewKeyDown;

        var results = new DataGrid
        {
            AutoGenerateColumns = true,
            IsReadOnly = true,
            CanUserAddRows = false,
            CanUserDeleteRows = false,
            Background = Brushes.White,
            Foreground = Brushes.Black,
            GridLinesVisibility = DataGridGridLinesVisibility.All
        };

        var grid = new Grid
        {
            Background = new SolidColorBrush(
                Color.FromRgb(30, 30, 30))
        };

        grid.RowDefinitions.Add(
            new RowDefinition
            {
                Height = new GridLength(3, GridUnitType.Star)
            });

        grid.RowDefinitions.Add(
            new RowDefinition
            {
                Height = new GridLength(6)
            });

        grid.RowDefinitions.Add(
            new RowDefinition
            {
                Height = new GridLength(2, GridUnitType.Star)
            });

        Grid.SetRow(editor, 0);
        grid.Children.Add(editor);

        var splitter = new GridSplitter
        {
            Height = 6,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Center,
            Background = Brushes.Gray,
            ResizeDirection = GridResizeDirection.Rows,
            ResizeBehavior = GridResizeBehavior.PreviousAndNext
        };

        Grid.SetRow(splitter, 1);
        grid.Children.Add(splitter);

        Grid.SetRow(results, 2);
        grid.Children.Add(results);

        var tab = new TabItem
        {
            Header = $"Query {number}",
            Content = grid
        };

        var state = new QueryTabState
        {
            Tab = tab,
            Editor = editor,
            Results = results
        };

        tab.Tag = state;

        QueryTabs.Items.Add(tab);
        QueryTabs.SelectedItem = tab;

        editor.Focus();

        StatusText.Text = $"Created Query {number}";
    }

    // ---------------------------------------
    // SQL EDITOR KEYBOARD SHORTCUT
    // ---------------------------------------

    private async void Editor_PreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key == Key.Enter &&
            Keyboard.Modifiers == ModifierKeys.Shift)
        {
            e.Handled = true;

            await ExecuteSelectedSqlAsync();
        }

        // Ctrl + S saves current query
        if (e.Key == Key.S &&
            Keyboard.Modifiers == ModifierKeys.Control)
        {
            e.Handled = true;

            Save_Click(this, new RoutedEventArgs());
        }
    }

    // ---------------------------------------
    // EXECUTE BUTTON
    // ---------------------------------------

    private async void Execute_Click(
        object sender,
        RoutedEventArgs e)
    {
        await ExecuteSelectedSqlAsync();
    }

    // ---------------------------------------
    // EXECUTE SELECTED SQL
    // ---------------------------------------

    private async Task ExecuteSelectedSqlAsync()
    {
        var tab = CurrentTab;

        if (tab == null)
            return;

        if (_connection == null ||
            _connection.State != ConnectionState.Open)
        {
            StatusText.Text = "Connect to a database first.";

            MessageBox.Show(
                "Please connect to DuckDB or MySQL first.",
                "No database connection");

            return;
        }

        string sql = tab.Editor.SelectedText.Trim();

        if (string.IsNullOrWhiteSpace(sql))
        {
            StatusText.Text =
                "Select SQL text before executing. Use Shift + Enter.";

            return;
        }

        var stopwatch = Stopwatch.StartNew();

        try
        {
            StatusText.Text = "Executing SQL...";

            tab.Results.ItemsSource = null;

            await using var command =
                _connection.CreateCommand();

            command.CommandText = sql;

            command.CommandTimeout = 120;

            await using var reader =
                await command.ExecuteReaderAsync();

            if (reader.FieldCount > 0)
            {
                var table = new DataTable();

                table.Load(reader);

                tab.Results.ItemsSource = table.DefaultView;

                stopwatch.Stop();

                StatusText.Text =
                    $"Success | {table.Rows.Count:N0} rows | " +
                    $"{stopwatch.ElapsedMilliseconds:N0} ms";
            }
            else
            {
                int affected = reader.RecordsAffected;

                stopwatch.Stop();

                StatusText.Text =
                    $"Command executed successfully | " +
                    $"Affected rows: {affected} | " +
                    $"{stopwatch.ElapsedMilliseconds:N0} ms";
            }
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            StatusText.Text =
                $"SQL execution failed | {stopwatch.ElapsedMilliseconds} ms";

            ShowError("SQL execution error", ex);
        }
    }

    // ---------------------------------------
    // SAVE SQL QUERY
    // ---------------------------------------

    private void Save_Click(
        object sender,
        RoutedEventArgs e)
    {
        var tab = CurrentTab;

        if (tab == null)
            return;

        var dialog = new SaveFileDialog
        {
            Filter = "SQL Files (*.sql)|*.sql|All Files (*.*)|*.*",
            DefaultExt = ".sql",
            AddExtension = true,
            FileName = tab.FilePath == null
                ? "query.sql"
                : Path.GetFileName(tab.FilePath)
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            File.WriteAllText(
                dialog.FileName,
                tab.Editor.Text);

            tab.FilePath = dialog.FileName;

            tab.Tab.Header =
                Path.GetFileName(dialog.FileName);

            StatusText.Text =
                $"Saved: {dialog.FileName}";
        }
        catch (Exception ex)
        {
            ShowError("Unable to save SQL file", ex);
        }
    }

    // ---------------------------------------
    // MEANINGFUL ERROR DISPLAY
    // ---------------------------------------

    private void ShowError(
        string title,
        Exception exception)
    {
        string message = exception.Message;

        if (exception is MySqlException mysqlError)
        {
            message +=
                $"\n\nMySQL Error Number: {mysqlError.Number}" +
                $"\nSQL State: {mysqlError.SqlState}";
        }

        if (exception.InnerException != null)
        {
            message +=
                "\n\nAdditional information: " +
                exception.InnerException.Message;
        }

        MessageBox.Show(
            message,
            title,
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }

    // ---------------------------------------
    // WINDOW CLEANUP
    // ---------------------------------------

    protected override async void OnClosed(EventArgs e)
    {
        if (_connection != null)
        {
            await _connection.DisposeAsync();
            _connection = null;
        }

        base.OnClosed(e);
    }
}
