namespace ITAssetManagement.Models;

public enum AssetCategory
{
    Computer,
    Laptop,
    Monitor,
    Printer,
    NetworkEquipment,
    Peripheral,
    Furniture,
    Software,
    Other
}

public enum AssetStatus
{
    InUse,
    InStock,
    UnderRepair,
    WrittenOff,
    Lost
}

public enum UserRole
{
    Administrator,
    Manager,
    Viewer
}

public enum HistoryAction
{
    Created,
    Updated,
    StatusChanged,
    Deleted,
    InventoryCheck
}

public enum InventorySessionStatus
{
    InProgress,
    Completed
}

public static class EnumDisplay
{
    public static string ToRu(this AssetCategory c) => c switch
    {
        AssetCategory.Computer => "Компьютер",
        AssetCategory.Laptop => "Ноутбук",
        AssetCategory.Monitor => "Монитор",
        AssetCategory.Printer => "Принтер/МФУ",
        AssetCategory.NetworkEquipment => "Сетевое оборудование",
        AssetCategory.Peripheral => "Периферия",
        AssetCategory.Furniture => "Мебель",
        AssetCategory.Software => "ПО / лицензия",
        AssetCategory.Other => "Прочее",
        _ => c.ToString()
    };

    public static string ToRu(this AssetStatus s) => s switch
    {
        AssetStatus.InUse => "В эксплуатации",
        AssetStatus.InStock => "На складе",
        AssetStatus.UnderRepair => "В ремонте",
        AssetStatus.WrittenOff => "Списан",
        AssetStatus.Lost => "Утерян",
        _ => s.ToString()
    };

    public static string ToRu(this UserRole r) => r switch
    {
        UserRole.Administrator => "Администратор",
        UserRole.Manager => "Менеджер",
        UserRole.Viewer => "Наблюдатель",
        _ => r.ToString()
    };

    public static string ToRu(this HistoryAction a) => a switch
    {
        HistoryAction.Created => "Создание",
        HistoryAction.Updated => "Изменение",
        HistoryAction.StatusChanged => "Смена статуса",
        HistoryAction.Deleted => "Удаление",
        HistoryAction.InventoryCheck => "Инвентаризация",
        _ => a.ToString()
    };
}
