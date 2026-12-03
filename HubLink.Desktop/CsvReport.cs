using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
namespace HubLink.Desktop;
public static class CsvReport
{
    private static string Quote(string s) => "\"" + s.Replace("\"","\x22\x22") + "\"";
    public static async Task WriteAsync(Stream stream,IEnumerable<Shipment> rows)
    {
        if (stream.CanSeek) stream.SetLength(0);
        await using var writer = new StreamWriter(stream);
        await writer.WriteLineAsync("TrackingNumber,Origin,Destination,Status,LastUpdatedUtc");
        foreach (var r in rows)
            await writer.WriteLineAsync(string.Join(",",Quote(r.TrackingNumber),Quote(r.Origin),Quote(r.Destination),Quote(r.Status),Quote(r.LastUpdatedUtc.UtcDateTime.ToString("O"))));
    }
}
