using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ITAssetManagement.Models;
using ITAssetManagement.Mvvm;
using ITAssetManagement.Services;

namespace ITAssetManagement.ViewModels;

public class UsersViewModel : ObservableObject
{
    private readonly UserRepository _repo = new();

    public ObservableCollection<User> Users { get; } = new();
    public UserRole[] RoleValues { get; } = Enum.GetValues<UserRole>();

    private User? _selected;
    public User? Selected
    {
        get => _selected;
        set { SetProperty(ref _selected, value); (ToggleActiveCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
    }

    // Поля формы добавления
    public string NewUsername { get; set; } = "";
    public string NewFullName { get; set; } = "";
    public string NewPassword { get; set; } = "";
    public UserRole NewRole { get; set; } = UserRole.Viewer;

    private string _errorMessage = "";
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public ICommand AddUserCommand { get; }
    public ICommand ToggleActiveCommand { get; }

    public UsersViewModel()
    {
        AddUserCommand = new RelayCommand(OnAddUser);
        ToggleActiveCommand = new RelayCommand(OnToggleActive, () => Selected != null);
        Reload();
    }

    private void Reload()
    {
        Users.Clear();
        foreach (var u in _repo.LoadAll().OrderBy(u => u.Username)) Users.Add(u);
    }

    private void OnAddUser()
    {
        ErrorMessage = "";
        if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewPassword))
        {
            ErrorMessage = "Укажите логин и пароль.";
            return;
        }
        if (NewPassword.Length < 6)
        {
            ErrorMessage = "Пароль должен содержать не менее 6 символов.";
            return;
        }

        var all = _repo.LoadAll();
        if (all.Any(u => u.Username.Equals(NewUsername, StringComparison.OrdinalIgnoreCase)))
        {
            ErrorMessage = "Пользователь с таким логином уже существует.";
            return;
        }

        var salt = PasswordHasher.GenerateSalt();
        var user = new User
        {
            Id = _repo.NextId(all),
            Username = NewUsername.Trim(),
            Salt = salt,
            PasswordHash = PasswordHasher.Hash(NewPassword, salt),
            FullName = NewFullName.Trim(),
            Role = NewRole,
            IsActive = true
        };
        all.Add(user);
        _repo.SaveAll(all);
        AppLogger.Instance.Audit("admin", "UserCreate", $"Username={user.Username}, Role={user.Role}");

        NewUsername = ""; NewFullName = ""; NewPassword = "";
        OnPropertyChanged(nameof(NewUsername));
        OnPropertyChanged(nameof(NewFullName));
        OnPropertyChanged(nameof(NewPassword));
        Reload();
    }

    private void OnToggleActive()
    {
        if (Selected is null) return;
        var all = _repo.LoadAll();
        var target = all.First(u => u.Id == Selected.Id);
        target.IsActive = !target.IsActive;
        _repo.SaveAll(all);
        AppLogger.Instance.Audit("admin", "UserToggleActive", $"Username={target.Username}, IsActive={target.IsActive}");
        Reload();
    }
}
