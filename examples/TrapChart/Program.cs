// How often each trap wins at a track, as bars. Works on the free key.
//
// Run: GREYHOUNDAPI_KEY=... dotnet run --project examples/TrapChart -- Romford
using GreyhoundApi;

using var greyhounds = new GreyhoundClient();

var name = args.Length > 0 ? args[0] : "Romford";
var track = (await greyhounds.Tracks.ListAsync()).Rows.FirstOrDefault(t => string.Equals(t.Text("name"), name, StringComparison.OrdinalIgnoreCase));
if (track.Text("track_id") is not { } id)
{
    Console.WriteLine($"No track is called {name}.");
    return;
}
foreach (var distance in (await greyhounds.Tracks.StatsAsync(id)).Row.Rows("trap_stats").OrderByDescending(d => d.Int("races")).Take(3))
{
    Console.WriteLine($"\n{name}, {distance.Int("distance_m")} metres, {distance.Int("races")} races");
    foreach (var t in distance.Rows("traps"))
    {
        var share = t.Number("win_pct") ?? 0;
        Console.WriteLine($"  Trap {t.Int("trap")}  {new string('#', (int)Math.Round(share)),-32} {share:F1}%");
    }
}
