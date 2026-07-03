using System.Windows.Input;
using ITAssetManagement.Models;
using ITAssetManagement.Mvvm;
using ITAssetManagement.Services;

namespace ITAssetManagement.ViewModels;

public class LoginViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private string _username = "";
    private string _errorMessage = "";
    private bool _isBusy;

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public ICommand LoginCommand { get; }

    public User? AuthenticatedUser { get; private set; }
    public event System.Action? LoginSucceeded;

    public LoginViewModel(AuthService authService)
    {
        _authService = authService;
        LoginCommand = new RelayCommand<string>(pwd => DoLogin(pwd ?? ""));
    }

    private void DoLogin(string password)
    {
        ErrorMessage = "";
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
        {
            ErrorMessage = "Введите логин и пароль.";
            return;
        }

        IsBusy = true;
        var result = _authService.Login(Username.Trim(), password);
        IsBusy = false;

        if (!result.Success)
        {
            ErrorMessage = result.Error ?? "Ошибка авторизации.";
            return;
        }

        AuthenticatedUser = result.User;
        LoginSucceeded?.Invoke();
    }
}
