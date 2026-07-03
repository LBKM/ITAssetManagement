using System;
using System.Collections.Generic;
using System.Linq;
using ITAssetManagement.Models;

namespace ITAssetManagement.Services;

public class AssetRepository
{
    private const string Header = "Id,InventoryNumber,Name,Category,SerialNumber,Manufacturer,ModelName,PurchaseDate,PurchaseCost,WarrantyUntil,Status,ResponsiblePerson,Location,Notes,CreatedAt,UpdatedAt,LastInventoryDate";

    public List<Asset> LoadAll()
    {
        var rows = CsvUtils.ReadAll(PathProvider.AssetsCsv);
        var list = new List<Asset>();
        for (int i = 1; i < rows.Count; i++)
        {
            var f = rows[i];
            if (f.Length < 17) continue;
            list.Add(new Asset
            {
                Id = int.Parse(f[0]),
                InventoryNumber = f[1],
                Name = f[2],
                Category = Enum.Parse<AssetCategory>(f[3]),
                SerialNumber = f[4],
                Manufacturer = f[5],
                ModelName = f[6],
                PurchaseDate = CsvUtils.ParseDate(f[7]),
                PurchaseCost = decimal.Parse(f[8], CsvUtils.Culture),
                WarrantyUntil = CsvUtils.ParseDateNullable(f[9]),
                Status = Enum.Parse<AssetStatus>(f[10]),
                ResponsiblePerson = f[11],
                Location = f[12],
                Notes = f[13],
                CreatedAt = CsvUtils.ParseDate(f[14]),
                UpdatedAt = CsvUtils.ParseDate(f[15]),
                LastInventoryDate = CsvUtils.ParseDateNullable(f[16])
            });
        }
        return list;
    }

    public void SaveAll(IEnumerable<Asset> assets)
    {
        var rows = assets.Select(a => CsvUtils.BuildRow(
            a.Id.ToString(), a.InventoryNumber, a.Name, a.Category.ToString(), a.SerialNumber,
            a.Manufacturer, a.ModelName, CsvUtils.DateToStr(a.PurchaseDate),
            a.PurchaseCost.ToString(CsvUtils.Culture), CsvUtils.DateToStr(a.WarrantyUntil),
            a.Status.ToString(), a.ResponsiblePerson, a.Location, a.Notes,
            CsvUtils.DateToStr(a.CreatedAt), CsvUtils.DateToStr(a.UpdatedAt),
            CsvUtils.DateToStr(a.LastInventoryDate)));
        CsvUtils.WriteAll(PathProvider.AssetsCsv, Header, rows);
    }

    public int NextId(List<Asset> assets) => assets.Count == 0 ? 1 : assets.Max(x => x.Id) + 1;

    public string NextInventoryNumber(List<Asset> assets)
    {
        int max = 0;
        foreach (var a in assets)
        {
            var digits = new string(a.InventoryNumber.Where(char.IsDigit).ToArray());
            if (int.TryParse(digits, out var n) && n > max) max = n;
        }
        return $"INV-{(max + 1):D6}";
    }
}
