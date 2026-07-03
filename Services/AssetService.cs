using System;
using System.Collections.Generic;
using System.Linq;
using ITAssetManagement.Models;

namespace ITAssetManagement.Services;

/// <summary>
/// Бизнес-логика работы с активами: CRUD + автоматическое ведение
/// истории изменений (audit trail) на каждое поле.
/// </summary>
public class AssetService
{
    private readonly AssetRepository _assetRepo = new();
    private readonly HistoryRepository _historyRepo = new();

    public List<Asset> GetAll() => _assetRepo.LoadAll()
        .OrderByDescending(a => a.UpdatedAt).ToList();

    public Asset CreateAsset(Asset asset, string actor)
    {
        var all = _assetRepo.LoadAll();
        asset.Id = _assetRepo.NextId(all);
        if (string.IsNullOrWhiteSpace(asset.InventoryNumber))
            asset.InventoryNumber = _assetRepo.NextInventoryNumber(all);
        asset.CreatedAt = DateTime.Now;
        asset.UpdatedAt = DateTime.Now;

        all.Add(asset);
        _assetRepo.SaveAll(all);

        LogHistory(asset.Id, asset.InventoryNumber, HistoryAction.Created, "", "", "Создан", actor,
            $"Создан актив «{asset.Name}»");
        AppLogger.Instance.Audit(actor, "AssetCreate", $"Id={asset.Id}, Inv={asset.InventoryNumber}, Name={asset.Name}");
        return asset;
    }

    public void UpdateAsset(Asset updated, string actor)
    {
        var all = _assetRepo.LoadAll();
        var idx = all.FindIndex(a => a.Id == updated.Id);
        if (idx < 0) throw new InvalidOperationException("Актив не найден.");

        var old = all[idx];
        CompareAndLog(old, updated, actor);

        updated.CreatedAt = old.CreatedAt;
        updated.UpdatedAt = DateTime.Now;
        all[idx] = updated;
        _assetRepo.SaveAll(all);
        AppLogger.Instance.Audit(actor, "AssetUpdate", $"Id={updated.Id}, Inv={updated.InventoryNumber}");
    }

    public void DeleteAsset(int assetId, string actor)
    {
        var all = _assetRepo.LoadAll();
        var asset = all.FirstOrDefault(a => a.Id == assetId);
        if (asset is null) return;

        all.RemoveAll(a => a.Id == assetId);
        _assetRepo.SaveAll(all);

        LogHistory(asset.Id, asset.InventoryNumber, HistoryAction.Deleted, "", "", "Удалён", actor,
            $"Удалён актив «{asset.Name}»");
        AppLogger.Instance.Audit(actor, "AssetDelete", $"Id={asset.Id}, Inv={asset.InventoryNumber}");
    }

    public List<AssetHistoryEntry> GetHistoryFor(int assetId) =>
        _historyRepo.LoadAll().Where(h => h.AssetId == assetId)
            .OrderByDescending(h => h.ChangedAt).ToList();

    public List<AssetHistoryEntry> GetAllHistory() =>
        _historyRepo.LoadAll().OrderByDescending(h => h.ChangedAt).ToList();

    private void CompareAndLog(Asset oldA, Asset newA, string actor)
    {
        void Cmp(string field, string oldVal, string newVal)
        {
            if (oldVal != newVal)
                LogHistory(newA.Id, newA.InventoryNumber,
                    field == "Status" ? HistoryAction.StatusChanged : HistoryAction.Updated,
                    field, oldVal, newVal, actor, "");
        }

        Cmp("Название", oldA.Name, newA.Name);
        Cmp("Категория", oldA.Category.ToRu(), newA.Category.ToRu());
        Cmp("Серийный номер", oldA.SerialNumber, newA.SerialNumber);
        Cmp("Производитель", oldA.Manufacturer, newA.Manufacturer);
        Cmp("Модель", oldA.ModelName, newA.ModelName);
        Cmp("Статус", oldA.Status.ToRu(), newA.Status.ToRu());
        Cmp("Ответственный", oldA.ResponsiblePerson, newA.ResponsiblePerson);
        Cmp("Местоположение", oldA.Location, newA.Location);
        Cmp("Стоимость", oldA.PurchaseCost.ToString(CsvUtils.Culture), newA.PurchaseCost.ToString(CsvUtils.Culture));
        Cmp("Гарантия до", CsvUtils.DateToStr(oldA.WarrantyUntil) ?? "", CsvUtils.DateToStr(newA.WarrantyUntil) ?? "");
        Cmp("Примечания", oldA.Notes, newA.Notes);
    }

    private void LogHistory(int assetId, string invNumber, HistoryAction action,
        string field, string oldVal, string newVal, string actor, string comment)
    {
        var all = _historyRepo.LoadAll();
        var entry = new AssetHistoryEntry
        {
            Id = _historyRepo.NextId(all),
            AssetId = assetId,
            InventoryNumber = invNumber,
            Action = action,
            FieldName = field,
            OldValue = oldVal,
            NewValue = newVal,
            ChangedBy = actor,
            ChangedAt = DateTime.Now,
            Comment = comment
        };
        _historyRepo.Append(entry);
    }
}
