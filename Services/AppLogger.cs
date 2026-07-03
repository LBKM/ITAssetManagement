using System;
using System.IO;

namespace ITAssetManagement.Services;

public enum LogLevel { Info, Warn, Error }

/// <summary>
/// Простой потокобезопасный файловый логгер с ежедневной ротацией.
/// В B2B-поставке это заменяет заглушку Console.WriteLine и даёт
/// администратору аудит-трейл на случай инцидентов.
/// </summary>
public sealed class AppLogger
{
    private static readonly Lazy<AppLogger> _instance = new(() => new AppLogger());
    public static AppLogger Instance => _instance.Value;

    private readonly object _lock = new();

    private AppLogger() { }

    private string CurrentLogFile =>
        Path.Combine(PathProvider.LogsDirectory, $"app-{DateTime.Now:yyyy-MM-dd}.log");

    public void Info(string message) => Write(LogLevel.Info, message);
    public void Warn(string message) => Write(LogLevel.Warn, message);
    public void Error(string message) => Write(LogLevel.Error, message);

    public void Write(LogLevel level, string message)
    {
        try
        {
            Directory.CreateDirectory(PathProvider.LogsDirectory);
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level.ToString().ToUpperInvariant(),-5}] {message}";
            lock (_lock)
            {
                File.AppendAllText(CurrentLogFile, line + Environment.NewLine);
            }
        }
        catch
        {
            // Логирование не должно ронять приложение
        }
    }

    /// <summary>Логирует действие пользователя в структурированном виде — удобно для аудита.</summary>
    public void Audit(string username, string action, string details) =>
        Info($"AUDIT | user={username} | action={action} | {details}");
}
