using System;
using System.IO;
using System.Windows;
using ITAssetManagement.Services;
using ITAssetManagement.Views;

namespace ITAssetManagement;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Гарантируем наличие рабочих папок рядом с исполняемым файлом
        Directory.CreateDirectory(PathProvider.DataDirectory);
        Directory.CreateDirectory(PathProvider.LogsDirectory);

        AppLogger.Instance.Info("Приложение запущено. Версия 1.0.0");

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            AppLogger.Instance.Error("Необработанное исключение домена: " + args.ExceptionObject);
        };

        DispatcherUnhandledException += (_, args) =>
        {
            AppLogger.Instance.Error("Необработанное исключение UI-потока: " + args.Exception);
            MessageBox.Show("Произошла непредвиденная ошибка. Подробности записаны в лог.\n\n" + args.Exception.Message,
                "IT Asset Management", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        var login = new LoginWindow();
        login.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        AppLogger.Instance.Info("Приложение завершает работу.");
        base.OnExit(e);
    }
}
