using System.Collections.ObjectModel;
using ITAssetManagement.Models;
using ITAssetManagement.Mvvm;
using ITAssetManagement.Services;

namespace ITAssetManagement.ViewModels;

public class HistoryViewModel : ObservableObject
{
    public ObservableCollection<AssetHistoryEntry> Entries { get; } = new();
    public string WindowTitle { get; }

    public HistoryViewModel(AssetService assetService, Asset? asset)
    {
        var list = asset != null
            ? assetService.GetHistoryFor(asset.Id)
            : assetService.GetAllHistory();

        foreach (var e in list) Entries.Add(e);

        WindowTitle = asset != null
            ? $"История изменений — {asset.Name} ({asset.InventoryNumber})"
            : "История изменений — все активы";
    }
}
