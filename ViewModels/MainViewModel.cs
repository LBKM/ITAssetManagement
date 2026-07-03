using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ITAssetManagement.Models;
using ITAssetManagement.Mvvm;
using ITAssetManagement.Services;
using ITAssetManagement.Views;

namespace ITAssetManagement.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly AssetService _assetService = new();
    private readonly AuthService _authService;

    public User CurrentUser { get; }
    public bool CanEdit => CurrentUser.Role is UserRole.Administrator or UserRole.Manager;
    public bool IsAdmin => CurrentUser.Role == UserRole.Administrator;

    public ObservableCollection<Asset> Assets { get; } = new();
    public ObservableCollection<Asset> FilteredAssets { get; } = new();

    private Asset? _selectedAsset;
    public Asset? SelectedAsset
    {
        get => _selectedAsset;
        set { SetProperty(ref _selectedAsset, value); (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
    }

    private string _searchText = "";
    public string SearchText
    {
        get => _searchText;
        set { SetProperty(ref _searchText, value); ApplyFilter(); }
    }

    private string _categoryFilter = "Все категории";
    public string CategoryFilter
    {
        get => _categoryFilter;
        set { SetProperty(ref _categoryFilter, value); ApplyFilter(); }
    }

    private string _statusFilter = "Все статусы";
    public string StatusFilter
    {
        get => _statusFilter;
        set { SetProperty(ref _statusFilter, value); ApplyFilter(); }
    }

    public string[] CategoryOptions { get; }
    public string[] StatusOptions { get; }

    // Dashboard-сводка
    public int TotalCount => Assets.Count;
    public int InUseCount => Assets.Count(a => a.Status == AssetStatus.InUse);
    public int InStockCount => Assets.Count(a => a.Status == AssetStatus.InStock);
    public int RepairCount => Assets.Count(a => a.Status == AssetStatus.UnderRepair);
    public int WrittenOffCount => Assets.Count(a => a.Status == AssetStatus.WrittenOff);
    public int LostCount => Assets.Count(a => a.Status == AssetStatus.Lost);
    public decimal TotalValue => Assets.Where(a => a.Status != AssetStatus.WrittenOff).Sum(a => a.PurchaseCost);
    public int WarrantyExpiringSoonCount => Assets.Count(a => a.WarrantyExpiringSoon);

    public string StatusBarText => $"Пользователь: {CurrentUser.FullName} ({CurrentUser.Role.ToRu()})   |   Всего активов: {TotalCount}";

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand HistoryCommand { get; }
    public ICommand AllHistoryCommand { get; }
    public ICommand InventoryCommand { get; }
    public ICommand ExportCsvCommand { get; }
    public ICommand ManageUsersCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand LogoutCommand { get; }

    public event Action? RequestLogout;

    public MainViewModel(AuthService authService)
    {
        _authService = authService;
        CurrentUser = authService.CurrentUser!;

        CategoryOptions = new[] { "Все категории" }
            .Concat(Enum.GetValues<AssetCategory>().Select(c => c.ToRu())).ToArray();
        StatusOptions = new[] { "Все статусы" }
            .Concat(Enum.GetValues<AssetStatus>().Select(s => s.ToRu())).ToArray();

        AddCommand = new RelayCommand(OnAdd, () => CanEdit);
        EditCommand = new RelayCommand(OnEdit, () => CanEdit && SelectedAsset != null);
        DeleteCommand = new RelayCommand(OnDelete, () => CanEdit && SelectedAsset != null);
        HistoryCommand = new RelayCommand(OnHistory, () => SelectedAsset != null);
        AllHistoryCommand = new RelayCommand(OnAllHistory);
        InventoryCommand = new RelayCommand(OnInventory, () => CanEdit);
        ExportCsvCommand = new RelayCommand(OnExport);
        ManageUsersCommand = new RelayCommand(OnManageUsers, () => IsAdmin);
        RefreshCommand = new RelayCommand(LoadAssets);
        LogoutCommand = new RelayCommand(OnLogout);

        LoadAssets();
    }

    public void LoadAssets()
    {
        Assets.Clear();
        foreach (var a in _assetService.GetAll()) Assets.Add(a);
        ApplyFilter();
        RaiseDashboardChanged();
    }

    private void ApplyFilter()
    {
        FilteredAssets.Clear();
        IEnumerable<Asset> q = Assets;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var s = SearchText.Trim();
            q = q.Where(a =>
                a.Name.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                a.InventoryNumber.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                a.SerialNumber.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                a.ResponsiblePerson.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                a.Location.Contains(s, StringComparison.OrdinalIgnoreCase));
        }

        if (CategoryFilter != "Все категории")
            q = q.Where(a => a.Category.ToRu() == CategoryFilter);

        if (StatusFilter != "Все статусы")
            q = q.Where(a => a.Status.ToRu() == StatusFilter);

        foreach (var a in q) FilteredAssets.Add(a);
    }

    private void RaiseDashboardChanged()
    {
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(InUseCount));
        OnPropertyChanged(nameof(InStockCount));
        OnPropertyChanged(nameof(RepairCount));
        OnPropertyChanged(nameof(WrittenOffCount));
        OnPropertyChanged(nameof(LostCount));
        OnPropertyChanged(nameof(TotalValue));
        OnPropertyChanged(nameof(WarrantyExpiringSoonCount));
        OnPropertyChanged(nameof(StatusBarText));
    }

    private void OnAdd()
    {
        var vm = new AssetEditViewModel(null, CurrentUser.Username);
        var win = new AssetEditWindow { DataContext = vm, Owner = Application.Current.MainWindow };
        if (win.ShowDialog() == true) LoadAssets();
    }

    private void OnEdit()
    {
        if (SelectedAsset is null) return;
        var vm = new AssetEditViewModel(SelectedAsset, CurrentUser.Username);
        var win = new AssetEditWindow { DataContext = vm, Owner = Application.Current.MainWindow };
        if (win.ShowDialog() == true) LoadAssets();
    }

    private void OnDelete()
    {
        if (SelectedAsset is null) return;
        var res = MessageBox.Show(
            $"Удалить актив «{SelectedAsset.Name}» ({SelectedAsset.InventoryNumber})?\nДействие будет зафиксировано в истории.",
            "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (res != MessageBoxResult.Yes) return;

        _assetService.DeleteAsset(SelectedAsset.Id, CurrentUser.Username);
        LoadAssets();
    }

    private void OnHistory()
    {
        if (SelectedAsset is null) return;
        var vm = new HistoryViewModel(_assetService, SelectedAsset);
        var win = new HistoryWindow { DataContext = vm, Owner = Application.Current.MainWindow };
        win.ShowDialog();
    }

    private void OnAllHistory()
    {
        var vm = new HistoryViewModel(_assetService, null);
        var win = new HistoryWindow { DataContext = vm, Owner = Application.Current.MainWindow };
        win.ShowDialog();
    }

    private void OnInventory()
    {
        var vm = new InventoryViewModel(CurrentUser.Username);
        var win = new InventoryWindow { DataContext = vm, Owner = Application.Current.MainWindow };
        win.ShowDialog();
        LoadAssets();
    }

    private void OnExport()
    {
        var dlg = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV файлы (*.csv)|*.csv",
            FileName = $"assets_export_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            var lines = new System.Collections.Generic.List<string>
            {
                "Инв.№,Наименование,Категория,Статус,Ответственный,Местоположение,Стоимость,Гарантия до"
            };
            foreach (var a in FilteredAssets)
            {
                lines.Add(CsvUtils.BuildRow(
                    a.InventoryNumber, a.Name, a.Category.ToRu(), a.Status.ToRu(),
                    a.ResponsiblePerson, a.Location, a.PurchaseCost.ToString(CsvUtils.Culture),
                    a.WarrantyUntil?.ToString("yyyy-MM-dd") ?? ""));
            }
            System.IO.File.WriteAllLines(dlg.FileName, lines, new System.Text.UTF8Encoding(true));
            AppLogger.Instance.Audit(CurrentUser.Username, "ExportCsv", $"Файл: {dlg.FileName}, строк: {FilteredAssets.Count}");
            MessageBox.Show("Экспорт выполнен успешно.", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            AppLogger.Instance.Error("Ошибка экспорта CSV: " + ex);
            MessageBox.Show("Не удалось экспортировать файл: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OnManageUsers()
    {
        var win = new UsersWindow { Owner = Application.Current.MainWindow };
        win.ShowDialog();
    }

    private void OnLogout()
    {
        _authService.Logout();
        RequestLogout?.Invoke();
    }
}
