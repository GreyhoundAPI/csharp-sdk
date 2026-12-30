// A dog's career and its latest runs. Needs a paid plan.
//
// Run: GREYHOUNDAPI_KEY=... dotnet run --project examples/DogReport -- "Miami Yeats"
using GreyhoundApi;

using var greyhounds = new GreyhoundClient();

var name = args.Length > 0 ? args[0] : "Miami Yeats";
var found = (await greyhounds.Dogs.SearchAsync(name: name, limit: 5)).Rows;
if (found.Count == 0)
{
    Console.WriteLine($"No dog is called {name}.");
    return;
}
var id = found[0].Text("dog_id")!;
var dog = (await greyhounds.Dogs.GetAsync(id)).Row;
Console.WriteLine($"{dog.Text("name")} ({dog.Text("sire")} - {dog.Text("dam")}): {dog.Int("career.total_wins")} wins in {dog.Int("career.total_races")} races\n");
foreach (var run in (await greyhounds.Dogs.FormAsync(id, limit: 10)).Rows)
{
    Console.WriteLine($"  {run.Text("date_local")}  {run.Text("track"),-20} {run.Int("distance_m"),4}m  trap {run.Int("trap")}  {run.Text("position") ?? "-",2}  {run.Number("run_time_s")}");
}
