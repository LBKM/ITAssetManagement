using System;

namespace ITAssetManagement.Models;

public class AssetHistoryEntry
{
    public int Id { get; set; }
    public int AssetId { get; set; }
    public string InventoryNumber { get; set; } = "";
    public HistoryAction Action { get; set; }
    public string FieldName { get; set; } = "";
    public string OldValue { get; set; } = "";
    public string NewValue { get; set; } = "";
    public string ChangedBy { get; set; } = "";
    public DateTime ChangedAt { get; set; }
    public string Comment { get; set; } = "";
}
