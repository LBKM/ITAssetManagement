using System.Windows;
using ITAssetManagement.ViewModels;

namespace ITAssetManagement.Views;

public partial class AssetEditWindow : Window
{
    public AssetEditWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            if (DataContext is AssetEditViewModel vm)
                vm.RequestClose += ok => { DialogResult = ok; Close(); };
        };
    }

    private void Save_Click(object sender, RoutedEventArgs e) =>
        (DataContext as AssetEditViewModel)?.SaveCommand.Execute(null);

    private void Cancel_Click(object sender, RoutedEventArgs e) =>
        (DataContext as AssetEditViewModel)?.CancelCommand.Execute(null);
}
