using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using HubLink.Desktop.ViewModels;
namespace HubLink.Desktop.Views;
public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();
    private async void Export(object? sender,RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel vm) return;
        var rows = vm.Visible;
        if (rows.Length == 0) { vm.Message = "No displayed shipments to export."; return; }
        try
        {
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions {
                SuggestedFileName = $"HubLink_{vm.Branch}_{vm.Filter}.csv",DefaultExtension="csv" });
            if (file == null) return;
            await using var stream = await file.OpenWriteAsync();
            await CsvReport.WriteAsync(stream,rows);
            vm.Message = $"Exported {rows.Length} shipments.";
        }
        catch (Exception ex) { vm.Message = $"Export failed: {ex.Message}"; }
    }
}
