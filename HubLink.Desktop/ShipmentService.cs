using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
namespace HubLink.Desktop;
public record Shipment(string TrackingNumber,string BranchCode,string Origin,string Destination,string Status,DateTimeOffset LastUpdatedUtc);
public record BranchData(string BranchCode,List<Shipment> Shipments);
public record Settings(string BaseUrl,string BranchCode,string Path,string Mode,int TimeoutSeconds);
public static class ShipmentService
{
    private static readonly HttpClient Client = new();
    public static async Task<BranchData> LoadAsync()
    {
        var json = await File.ReadAllTextAsync(System.IO.Path.Combine(AppContext.BaseDirectory,"settings.json"));
        var s = JsonSerializer.Deserialize<Settings>(json) ?? throw new InvalidDataException("Check settings.json.");
        var uri = new UriBuilder(new Uri(new Uri(s.BaseUrl),s.Path));
        uri.Query = "branchCode=" + Uri.EscapeDataString(s.BranchCode) +
            (string.IsNullOrEmpty(s.Mode) ? "" : "&mode=" + Uri.EscapeDataString(s.Mode));
        using var timer = new CancellationTokenSource(TimeSpan.FromSeconds(s.TimeoutSeconds));
        using var response = await Client.GetAsync(uri.Uri,timer.Token);
        response.EnsureSuccessStatusCode();
        var data = await response.Content.ReadFromJsonAsync<BranchData>(cancellationToken:timer.Token);
        if (data?.Shipments == null || data.BranchCode != s.BranchCode ||
            data.Shipments.Any(r => r == null || r.BranchCode != s.BranchCode ||
                string.IsNullOrWhiteSpace(r.TrackingNumber) || string.IsNullOrWhiteSpace(r.Origin) ||
                string.IsNullOrWhiteSpace(r.Destination) || r.LastUpdatedUtc == default ||
                r.Status is not ("Pending" or "InTransit" or "Delivered" or "Exception")))
            throw new InvalidDataException("Unexpected shipment data.");
        return data;
    }
}
