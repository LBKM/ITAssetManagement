using System.Windows;
using ITAssetManagement.ViewModels;

namespace ITAssetManagement.Views;

public partial class UsersWindow : Window
{
    public UsersWindow()
    {
        InitializeComponent();
        DataContext = new UsersViewModel();
    }
}
