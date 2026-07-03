using System;

namespace ITAssetManagement.Models;

public class Asset
{
    public int Id { get; set; }
    public string InventoryNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public AssetCategory Category { get; set; }
    public string SerialNumber { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string ModelName { get; set; } = "";
    public DateTime PurchaseDate { get; set; }
    public decimal PurchaseCost { get; set; }
    public DateTime? WarrantyUntil { get; set; }
    public AssetStatus Status { get; set; }
    public string ResponsiblePerson { get; set; } = "";
    public string Location { get; set; } = "";
    public string Notes { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? LastInventoryDate { get; set; }
    public bool VerifiedInCurrentSession { get; set; }

    public bool WarrantyExpiringSoon =>
        WarrantyUntil.HasValue &&
        WarrantyUntil.Value >= DateTime.Today &&
        WarrantyUntil.Value <= DateTime.Today.AddDays(30);

    public bool WarrantyExpired =>
        WarrantyUntil.HasValue && WarrantyUntil.Value < DateTime.Today;

    public Asset Clone() => (Asset)MemberwiseClone();
}
