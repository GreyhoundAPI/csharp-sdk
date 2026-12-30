// Yesterday's winners, track by track. Works on the free key.
//
// Run: GREYHOUNDAPI_KEY=... dotnet run --project examples/Quickstart -- GB
using GreyhoundApi;

using var greyhounds = new GreyhoundClient();

var day = await greyhounds.Results.YesterdayAsync(region: args.Length > 0 ? args[0] : "GB");
var races = await day.TakeAsync(500);
foreach (var track in races.GroupBy(r => r.Text("track.name")).OrderBy(t => t.Key))
{
    Console.WriteLine($"\n{track.Key}");
    foreach (var race in track.OrderBy(r => r.Text("scheduled_start.utc")))
    {
        var first = race.Rows("result.positions").FirstOrDefault(p => p.Int("position") == 1);
        Console.WriteLine($"  {race.Text("grade"),-4} {race.Int("distance_m"),4}m  trap {first.Text("trap") ?? "-"}  {first.Text("dog_name") ?? "no result"}");
    }
}
if (races.Count == 0)
{
    Console.WriteLine("No races were run yesterday.");
}
