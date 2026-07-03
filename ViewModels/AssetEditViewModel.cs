using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ITAssetManagement.Models;
using ITAssetManagement.Mvvm;
using ITAssetManagement.Services;

namespace ITAssetManagement.ViewModels;

public class AssetEditViewModel : ObservableObject
{
    private readonly AssetService _assetService = new();
    private readonly bool _isNew;
    private readonly int _assetId;
    private readonly string _actor;

    public string WindowTitle => _isNew ? "Новый актив" : "Редактирование актива";

    public string InventoryNumber { get; set; }
    public string Name { get; set; }
    public string SerialNumber { get; set; }
    public string Manufacturer { get; set; }
    public string ModelName { get; set; }
    public DateTime PurchaseDate { get; set; }
    public string PurchaseCost { get; set; }
    public DateTime? WarrantyUntil { get; set; }
    public string ResponsiblePerson { get; set; }
    public string Location { get; set; }
    public string Notes { get; set; }

    public AssetCategory[] CategoryValues { get; } = Enum.GetValues<AssetCategory>();
    public AssetStatus[] StatusValues { get; } = Enum.GetValues<AssetStatus>();
    public AssetCategory SelectedCategory { get; set; }
    public AssetStatus SelectedStatus { get; set; }

    private string _errorMessage = "";
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action<bool>? RequestClose;

    public AssetEditViewModel(Asset? existing, string actor)
    {
        _actor = actor;
        _isNew = existing is null;
        _assetId = existing?.Id ?? 0;

        InventoryNumber = existing?.InventoryNumber ?? "";
        Name = existing?.Name ?? "";
        SerialNumber = existing?.SerialNumber ?? "";
        Manufacturer = existing?.Manufacturer ?? "";
        ModelName = existing?.ModelName ?? "";
        PurchaseDate = existing?.PurchaseDate ?? DateTime.Today;
        PurchaseCost = existing?.PurchaseCost.ToString(CsvUtils.Culture) ?? "0";
        WarrantyUntil = existing?.WarrantyUntil;
        ResponsiblePerson = existing?.ResponsiblePerson ?? "";
        Location = existing?.Location ?? "";
        Notes = existing?.Notes ?? "";
        SelectedCategory = existing?.Category ?? AssetCategory.Computer;
        SelectedStatus = existing?.Status ?? AssetStatus.InStock;

        SaveCommand = new RelayCommand(OnSave);
        CancelCommand = new RelayCommand(() => RequestClose?.Invoke(false));
    }

    private void OnSave()
    {
        ErrorMessage = "";
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Укажите наименование актива.";
            return;
        }
        if (!decimal.TryParse(PurchaseCost.Replace(",", "."), System.Globalization.NumberStyles.Any,
                CsvUtils.Culture, out var cost) || cost < 0)
        {
            ErrorMessage = "Некорректная стоимость. Используйте число, например 12500.50";
            return;
        }

        var asset = new Asset
        {
            Id = _assetId,
            InventoryNumber = InventoryNumber.Trim(),
            Name = Name.Trim(),
            Category = SelectedCategory,
            SerialNumber = SerialNumber?.Trim() ?? "",
            Manufacturer = Manufacturer?.Trim() ?? "",
            ModelName = ModelName?.Trim() ?? "",
            PurchaseDate = PurchaseDate,
            PurchaseCost = cost,
            WarrantyUntil = WarrantyUntil,
            Status = SelectedStatus,
            ResponsiblePerson = ResponsiblePerson?.Trim() ?? "",
            Location = Location?.Trim() ?? "",
            Notes = Notes?.Trim() ?? ""
        };

        try
        {
            if (_isNew) _assetService.CreateAsset(asset, _actor);
            else _assetService.UpdateAsset(asset, _actor);
            RequestClose?.Invoke(true);
        }
        catch (Exception ex)
        {
            AppLogger.Instance.Error("Ошибка сохранения актива: " + ex);
            ErrorMessage = "Не удалось сохранить: " + ex.Message;
        }
    }
}
