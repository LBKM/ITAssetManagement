using System;

namespace ITAssetManagement.Models;

public class InventorySession
{
    public int Id { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public string ConductedBy { get; set; } = "";
    public InventorySessionStatus Status { get; set; }
    public int TotalAssets { get; set; }
    public int VerifiedCount { get; set; }
    public int MissingCount { get; set; }
    public string Notes { get; set; } = "";
}

public class InventorySessionItem
{
    public int SessionId { get; set; }
    public int AssetId { get; set; }
    public string InventoryNumber { get; set; } = "";
    public bool Verified { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string Notes { get; set; } = "";
}
