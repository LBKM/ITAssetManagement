using System;
using System.IO;

namespace ITAssetManagement.Services;

/// <summary>
/// Централизованный доступ к рабочим директориям приложения.
/// Данные и логи хранятся рядом с исполняемым файлом, что удобно
/// для развёртывания на клиентских машинах без установки БД.
/// </summary>
public static class PathProvider
{
    public static string BaseDirectory => AppDomain.CurrentDomain.BaseDirectory;
    public static string DataDirectory => Path.Combine(BaseDirectory, "Data");
    public static string LogsDirectory => Path.Combine(BaseDirectory, "Logs");

    public static string UsersCsv => Path.Combine(DataDirectory, "users.csv");
    public static string AssetsCsv => Path.Combine(DataDirectory, "assets.csv");
    public static string HistoryCsv => Path.Combine(DataDirectory, "asset_history.csv");
    public static string InventorySessionsCsv => Path.Combine(DataDirectory, "inventory_sessions.csv");
    public static string InventorySessionItemsCsv => Path.Combine(DataDirectory, "inventory_session_items.csv");
}
