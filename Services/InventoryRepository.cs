using System;
using System.Collections.Generic;
using System.Linq;
using ITAssetManagement.Models;

namespace ITAssetManagement.Services;

public class InventoryRepository
{
    private const string SessionHeader = "Id,StartedAt,FinishedAt,ConductedBy,Status,TotalAssets,VerifiedCount,MissingCount,Notes";
    private const string ItemHeader = "SessionId,AssetId,InventoryNumber,Verified,VerifiedAt,Notes";

    public List<InventorySession> LoadSessions()
    {
        var rows = CsvUtils.ReadAll(PathProvider.InventorySessionsCsv);
        var list = new List<InventorySession>();
        for (int i = 1; i < rows.Count; i++)
        {
            var f = rows[i];
            if (f.Length < 9) continue;
            list.Add(new InventorySession
            {
                Id = int.Parse(f[0]),
                StartedAt = CsvUtils.ParseDate(f[1]),
                FinishedAt = CsvUtils.ParseDateNullable(f[2]),
                ConductedBy = f[3],
                Status = Enum.Parse<InventorySessionStatus>(f[4]),
                TotalAssets = int.Parse(f[5]),
                VerifiedCount = int.Parse(f[6]),
                MissingCount = int.Parse(f[7]),
                Notes = f[8]
            });
        }
        return list;
    }

    public void SaveSessions(IEnumerable<InventorySession> sessions)
    {
        var rows = sessions.Select(s => CsvUtils.BuildRow(
            s.Id.ToString(), CsvUtils.DateToStr(s.StartedAt), CsvUtils.DateToStr(s.FinishedAt),
            s.ConductedBy, s.Status.ToString(), s.TotalAssets.ToString(),
            s.VerifiedCount.ToString(), s.MissingCount.ToString(), s.Notes));
        CsvUtils.WriteAll(PathProvider.InventorySessionsCsv, SessionHeader, rows);
    }

    public List<InventorySessionItem> LoadItems()
    {
        var rows = CsvUtils.ReadAll(PathProvider.InventorySessionItemsCsv);
        var list = new List<InventorySessionItem>();
        for (int i = 1; i < rows.Count; i++)
        {
            var f = rows[i];
            if (f.Length < 6) continue;
            list.Add(new InventorySessionItem
            {
                SessionId = int.Parse(f[0]),
                AssetId = int.Parse(f[1]),
                InventoryNumber = f[2],
                Verified = f[3] == "1",
                VerifiedAt = CsvUtils.ParseDateNullable(f[4]),
                Notes = f[5]
            });
        }
        return list;
    }

    public void SaveItems(IEnumerable<InventorySessionItem> items)
    {
        var rows = items.Select(it => CsvUtils.BuildRow(
            it.SessionId.ToString(), it.AssetId.ToString(), it.InventoryNumber,
            it.Verified ? "1" : "0", CsvUtils.DateToStr(it.VerifiedAt), it.Notes));
        CsvUtils.WriteAll(PathProvider.InventorySessionItemsCsv, ItemHeader, rows);
    }

    public int NextSessionId(List<InventorySession> sessions) => sessions.Count == 0 ? 1 : sessions.Max(x => x.Id) + 1;
}
