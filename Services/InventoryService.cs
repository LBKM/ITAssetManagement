using System;
using System.Collections.Generic;
using System.Linq;
using ITAssetManagement.Models;

namespace ITAssetManagement.Services;

/// <summary>
/// Логика проведения инвентаризации: открыть сессию, отмечать активы
/// как найденные, закрыть сессию с автоматическим выявлением недостачи.
/// </summary>
public class InventoryService
{
    private readonly InventoryRepository _repo = new();
    private readonly AssetRepository _assetRepo = new();
    private readonly HistoryRepository _historyRepo = new();

    public InventorySession? GetActiveSession() =>
        _repo.LoadSessions().FirstOrDefault(s => s.Status == InventorySessionStatus.InProgress);

    public List<InventorySession> GetAllSessions() =>
        _repo.LoadSessions().OrderByDescending(s => s.StartedAt).ToList();

    public InventorySession StartSession(string actor)
    {
        var existing = GetActiveSession();
        if (existing != null) return existing;

        var sessions = _repo.LoadSessions();
        var assets = _assetRepo.LoadAll().Where(a => a.Status != AssetStatus.WrittenOff).ToList();

        var session = new InventorySession
        {
            Id = _repo.NextSessionId(sessions),
            StartedAt = DateTime.Now,
            ConductedBy = actor,
            Status = InventorySessionStatus.InProgress,
            TotalAssets = assets.Count,
            VerifiedCount = 0,
            MissingCount = 0,
            Notes = ""
        };
        sessions.Add(session);
        _repo.SaveSessions(sessions);

        var items = _repo.LoadItems();
        items.AddRange(assets.Select(a => new InventorySessionItem
        {
            SessionId = session.Id,
            AssetId = a.Id,
            InventoryNumber = a.InventoryNumber,
            Verified = false
        }));
        _repo.SaveItems(items);

        AppLogger.Instance.Audit(actor, "InventoryStart", $"SessionId={session.Id}, Assets={assets.Count}");
        return session;
    }

    public List<InventorySessionItem> GetItems(int sessionId) =>
        _repo.LoadItems().Where(i => i.SessionId == sessionId).ToList();

    public void MarkVerified(int sessionId, int assetId, string actor, string notes = "")
    {
        var items = _repo.LoadItems();
        var item = items.FirstOrDefault(i => i.SessionId == sessionId && i.AssetId == assetId);
        if (item is null) return;

        item.Verified = true;
        item.VerifiedAt = DateTime.Now;
        item.Notes = notes;
        _repo.SaveItems(items);
    }

    public InventorySession FinishSession(int sessionId, string actor)
    {
        var sessions = _repo.LoadSessions();
        var session = sessions.First(s => s.Id == sessionId);
        var items = _repo.LoadItems().Where(i => i.SessionId == sessionId).ToList();

        session.VerifiedCount = items.Count(i => i.Verified);
        session.MissingCount = items.Count(i => !i.Verified);
        session.FinishedAt = DateTime.Now;
        session.Status = InventorySessionStatus.Completed;
        _repo.SaveSessions(sessions);

        // Помечаем активы: у найденных обновляем дату инвентаризации,
        // ненайденные помечаем как "Утерян" и пишем в историю.
        var assets = _assetRepo.LoadAll();
        var history = _historyRepo.LoadAll();
        int nextHistId = _historyRepo.NextId(history);

        foreach (var item in items)
        {
            var asset = assets.FirstOrDefault(a => a.Id == item.AssetId);
            if (asset is null) continue;

            if (item.Verified)
            {
                asset.LastInventoryDate = item.VerifiedAt ?? DateTime.Now;
                _historyRepo.Append(new AssetHistoryEntry
                {
                    Id = nextHistId++,
                    AssetId = asset.Id,
                    InventoryNumber = asset.InventoryNumber,
                    Action = HistoryAction.InventoryCheck,
                    FieldName = "Инвентаризация",
                    OldValue = "",
                    NewValue = "Подтверждён в наличии",
                    ChangedBy = actor,
                    ChangedAt = DateTime.Now,
                    Comment = $"Сессия #{sessionId}"
                });
            }
            else
            {
                var oldStatus = asset.Status.ToRu();
                asset.Status = AssetStatus.Lost;
                _historyRepo.Append(new AssetHistoryEntry
                {
                    Id = nextHistId++,
                    AssetId = asset.Id,
                    InventoryNumber = asset.InventoryNumber,
                    Action = HistoryAction.StatusChanged,
                    FieldName = "Статус",
                    OldValue = oldStatus,
                    NewValue = AssetStatus.Lost.ToRu(),
                    ChangedBy = actor,
                    ChangedAt = DateTime.Now,
                    Comment = $"Не подтверждён по итогам инвентаризации #{sessionId}"
                });
            }
        }
        _assetRepo.SaveAll(assets);

        AppLogger.Instance.Audit(actor, "InventoryFinish",
            $"SessionId={sessionId}, Verified={session.VerifiedCount}, Missing={session.MissingCount}");
        return session;
    }
}
