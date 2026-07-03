using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ITAssetManagement.Models;
using ITAssetManagement.Mvvm;
using ITAssetManagement.Services;

namespace ITAssetManagement.ViewModels;

public class InventoryRow : ObservableObject
{
    public int AssetId { get; set; }
    public string InventoryNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public string ResponsiblePerson { get; set; } = "";

    private bool _verified;
    public bool Verified
    {
        get => _verified;
        set => SetProperty(ref _verified, value);
    }
}

public class InventoryViewModel : ObservableObject
{
    private readonly InventoryService _inventoryService = new();
    private readonly AssetRepository _assetRepo = new();
    private readonly string _actor;

    public ObservableCollection<InventoryRow> Rows { get; } = new();
    public InventorySession? Session { get; private set; }

    private string _summary = "";
    public string Summary
    {
        get => _summary;
        set => SetProperty(ref _summary, value);
    }

    private bool _sessionActive;
    public bool SessionActive
    {
        get => _sessionActive;
        set => SetProperty(ref _sessionActive, value);
    }

    public ICommand StartCommand { get; }
    public ICommand FinishCommand { get; }
    public ICommand MarkAllVisibleCommand { get; }

    public InventoryViewModel(string actor)
    {
        _actor = actor;
        StartCommand = new RelayCommand(OnStart, () => !SessionActive);
        FinishCommand = new RelayCommand(OnFinish, () => SessionActive);
        MarkAllVisibleCommand = new RelayCommand(OnMarkAllVisible, () => SessionActive);

        var active = _inventoryService.GetActiveSession();
        if (active != null) LoadSession(active);
        else Summary = "Активная сессия инвентаризации не найдена. Нажмите «Начать инвентаризацию».";
    }

    private void OnStart()
    {
        var session = _inventoryService.StartSession(_actor);
        LoadSession(session);
    }

    private void LoadSession(InventorySession session)
    {
        Session = session;
        SessionActive = session.Status == InventorySessionStatus.InProgress;

        Rows.Clear();
        var assets = _assetRepo.LoadAll().ToDictionary(a => a.Id);
        var items = _inventoryService.GetItems(session.Id);
        foreach (var item in items)
        {
            assets.TryGetValue(item.AssetId, out var asset);
            var row = new InventoryRow
            {
                AssetId = item.AssetId,
                InventoryNumber = item.InventoryNumber,
                Name = asset?.Name ?? "(актив удалён)",
                Location = asset?.Location ?? "",
                ResponsiblePerson = asset?.ResponsiblePerson ?? "",
                Verified = item.Verified
            };
            row.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(InventoryRow.Verified) && row.Verified)
                    _inventoryService.MarkVerified(session.Id, row.AssetId, _actor);
            };
            Rows.Add(row);
        }

        UpdateSummary();
    }

    private void OnMarkAllVisible()
    {
        foreach (var r in Rows) r.Verified = true;
    }

    private void OnFinish()
    {
        if (Session is null) return;
        var notVerified = Rows.Count(r => !r.Verified);
        if (notVerified > 0)
        {
            var res = MessageBox.Show(
                $"Не подтверждено {notVerified} актив(ов). По завершении они будут автоматически помечены статусом «Утерян». Продолжить?",
                "Завершение инвентаризации", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res != MessageBoxResult.Yes) return;
        }

        var finished = _inventoryService.FinishSession(Session.Id, _actor);
        SessionActive = false;
        Summary = $"Инвентаризация #{finished.Id} завершена. Найдено: {finished.VerifiedCount} из {finished.TotalAssets}. Недостача: {finished.MissingCount}.";
        MessageBox.Show(Summary, "Инвентаризация завершена", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void UpdateSummary()
    {
        if (Session is null) return;
        var verified = Rows.Count(r => r.Verified);
        Summary = $"Сессия #{Session.Id} начата {Session.StartedAt:g}. Подтверждено {verified} из {Rows.Count}.";
    }
}
