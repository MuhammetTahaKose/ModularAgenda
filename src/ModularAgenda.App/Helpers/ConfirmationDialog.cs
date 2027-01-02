using System.Windows;

namespace ModularAgenda.App.Helpers;

public static class ConfirmationDialog
{
    public static bool ConfirmDelete()
    {
        var result = MessageBox.Show(
            "Bu kaydı silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        return result == MessageBoxResult.Yes;
    }
}