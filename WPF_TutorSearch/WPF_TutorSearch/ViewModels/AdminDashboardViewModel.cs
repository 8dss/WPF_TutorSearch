using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows;
using WPF_TutorSearch.Commands;
using WPF_TutorSearch.DataAccess;

namespace WPF_TutorSearch.ViewModels;

public class AdminDashboardViewModel : INotifyPropertyChanged
{
    private readonly DbTableService _dbService;

    public ObservableCollection<string> Tables { get; } =
        new ObservableCollection<string>(DbTableService.AllowedTables);

    private int _selectedTableIndex;
    public int SelectedTableIndex
    {
        get => _selectedTableIndex;
        set
        {
            if (_selectedTableIndex == value) return;
            _selectedTableIndex = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectedTable));
            System.Windows.Input.CommandManager.InvalidateRequerySuggested();
        }
    }

    public string? SelectedTable =>
        SelectedTableIndex >= 0 && SelectedTableIndex < Tables.Count ? Tables[SelectedTableIndex] : null;

    private DataView? _currentView;
    public DataView? CurrentView
    {
        get => _currentView;
        private set
        {
            _currentView = value;
            OnPropertyChanged();
        }
    }

    private DataTable? _currentTable;

    private string _statusText = "Выберите таблицу.";
    public string StatusText
    {
        get => _statusText;
        private set
        {
            _statusText = value;
            OnPropertyChanged();
        }
    }

    public RelayCommand PrevTableCommand { get; }
    public RelayCommand NextTableCommand { get; }
    public RelayCommand SelectTableCommand { get; }
    public RelayCommand LoadTableCommand { get; }
    public RelayCommand SaveTableCommand { get; }

    public AdminDashboardViewModel()
    {
        _dbService = new DbTableService();

        SelectedTableIndex = Tables.Count > 0 ? 0 : -1;

        PrevTableCommand = new RelayCommand(
            execute: _ => SelectedTableIndex--,
            canExecute: _ => Tables.Count > 0 && SelectedTableIndex > 0
        );

        NextTableCommand = new RelayCommand(
            execute: _ => SelectedTableIndex++,
            canExecute: _ => Tables.Count > 0 && SelectedTableIndex < Tables.Count - 1
        );

        SelectTableCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (obj is not string table) return;
                int idx = Tables.IndexOf(table);
                if (idx >= 0) SelectedTableIndex = idx;
            },
            canExecute: (obj) => obj is string s && Tables.Contains(s)
        );

        LoadTableCommand = new RelayCommand(
            execute: async _ => await LoadSelectedTableAsync(),
            canExecute: _ => !string.IsNullOrWhiteSpace(SelectedTable)
        );

        SaveTableCommand = new RelayCommand(
            execute: async _ => await SaveCurrentTableAsync(),
            canExecute: _ => _currentTable != null
        );

        StatusText = Tables.Count > 0
            ? "Выберите таблицу и нажмите “Загрузить”."
            : "Нет доступных таблиц.";
    }

    private async Task LoadSelectedTableAsync()
    {
        try
        {
            string? table = SelectedTable;
            if (string.IsNullOrWhiteSpace(table))
            {
                StatusText = "Таблица не выбрана.";
                CurrentView = null;
                _currentTable = null;
                return;
            }

            StatusText = "Загрузка...";
            var dt = await _dbService.LoadTableAsync(table);
            _currentTable = dt;
            CurrentView = dt.DefaultView;
            StatusText = $"Загружено: {table}. Можно редактировать и нажать “Сохранить”.";
            System.Windows.Input.CommandManager.InvalidateRequerySuggested();
        }
        catch (Exception ex)
        {
            StatusText = "Ошибка: " + ex.Message;
        }
    }

    private async Task SaveCurrentTableAsync()
    {
        try
        {
            if (_currentTable == null)
            {
                StatusText = "Сначала загрузите таблицу.";
                return;
            }

            await _dbService.SaveTableAsync(_currentTable);
            StatusText = "Сохранено (через транзакцию).";
        }
        catch (Exception ex)
        {
            StatusText = "Ошибка сохранения: " + ex.Message;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

