using System;
using System.Collections.Generic;
using System.Linq;
using ITAssetManagement.Models;

namespace ITAssetManagement.Services;

public class HistoryRepository
{
    private const string Header = "Id,AssetId,InventoryNumber,Action,FieldName,OldValue,NewValue,ChangedBy,ChangedAt,Comment";

    public List<AssetHistoryEntry> LoadAll()
    {
        var rows = CsvUtils.ReadAll(PathProvider.HistoryCsv);
        var list = new List<AssetHistoryEntry>();
        for (int i = 1; i < rows.Count; i++)
        {
            var f = rows[i];
            if (f.Length < 10) continue;
            list.Add(new AssetHistoryEntry
            {
                Id = int.Parse(f[0]),
                AssetId = int.Parse(f[1]),
                InventoryNumber = f[2],
                Action = Enum.Parse<HistoryAction>(f[3]),
                FieldName = f[4],
                OldValue = f[5],
                NewValue = f[6],
                ChangedBy = f[7],
                ChangedAt = CsvUtils.ParseDate(f[8]),
                Comment = f[9]
            });
        }
        return list;
    }

    public void Append(AssetHistoryEntry entry)
    {
        var row = CsvUtils.BuildRow(
            entry.Id.ToString(), entry.AssetId.ToString(), entry.InventoryNumber,
            entry.Action.ToString(), entry.FieldName, entry.OldValue, entry.NewValue,
            entry.ChangedBy, CsvUtils.DateToStr(entry.ChangedAt), entry.Comment);
        CsvUtils.AppendRow(PathProvider.HistoryCsv, Header, row);
    }

    public int NextId(List<AssetHistoryEntry> entries) => entries.Count == 0 ? 1 : entries.Max(x => x.Id) + 1;
}
