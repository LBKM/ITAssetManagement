using System.Windows;
using System.Windows.Input;
using ITAssetManagement.Services;
using ITAssetManagement.ViewModels;

namespace ITAssetManagement.Views;

public partial class LoginWindow : Window
{
    private readonly AuthService _authService = new();
    private readonly LoginViewModel _vm;

    public LoginWindow()
    {
        InitializeComponent();
        _vm = new LoginViewModel(_authService);
        _vm.LoginSucceeded += OnLoginSucceeded;
        DataContext = _vm;
        Loaded += (_, _) => UsernameBox.Focus();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        _vm.LoginCommand.Execute(PasswordBox.Password);
    }

    private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            _vm.LoginCommand.Execute(PasswordBox.Password);
    }

    private void OnLoginSucceeded()
    {
        var main = new MainWindow(_authService);
        Application.Current.MainWindow = main; // иначе Owner для дочерних окон будет указывать на уже закрытое окно входа
        main.Show();
        Close();
    }
}
