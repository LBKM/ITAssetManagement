using System.Windows;
using ITAssetManagement.Services;
using ITAssetManagement.ViewModels;

namespace ITAssetManagement.Views;

public partial class MainWindow : Window
{
    public MainWindow(AuthService authService)
    {
        InitializeComponent();
        var vm = new MainViewModel(authService);
        vm.RequestLogout += OnRequestLogout;
        DataContext = vm;
    }

    private void OnRequestLogout()
    {
        var login = new LoginWindow();
        Application.Current.MainWindow = login;
        login.Show();
        Close();
    }
}
