using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace HubLink.Desktop.ViewModels;
public partial class MainViewModel : ViewModelBase
{
    private IReadOnlyList<Shipment> rows = Array.Empty<Shipment>();
    public string[] Filters { get; } = {"All","Pending","InTransit","Delivered","Exception"};
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Visible))]
    public partial string Filter { get; set; } = "All";
    [ObservableProperty] public partial string Message { get; set; } = "Click Refresh to retrieve shipments.";
    [ObservableProperty] public partial string Branch { get; set; } = "Branch shipments";
    public Shipment[] Visible => rows.Where(r => Filter == "All" || r.Status == Filter).ToArray();
    public string Summary => $"Total {rows.Count}    " + string.Join("    ",Filters.Skip(1).Select(s=>$"{s} {rows.Count(r=>r.Status==s)}"));
    [RelayCommand]
    private async Task RefreshAsync()
    {
        Message = "Retrieving shipments…";
        try
        {
            var data = await ShipmentService.LoadAsync();
            rows = data.Shipments;
            Branch = data.BranchCode;
            Message = rows.Count == 0 ? "No shipments for this branch." : $"Loaded {rows.Count} shipments.";
        }
        catch (Exception ex)
        {
            rows = Array.Empty<Shipment>();
            Branch = "Refresh failed";
            Message = ex is OperationCanceledException ? "Request timed out. Click Refresh to retry." : $"Refresh failed: {ex.Message}";
        }
        OnPropertyChanged(nameof(Visible));
        OnPropertyChanged(nameof(Summary));
    }
}
