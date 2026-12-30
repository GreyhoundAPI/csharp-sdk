# Greyhound API: C# client

The official C# and .NET client for the [GreyhoundAPI](https://greyhoundapi.com): greyhound racing results, racecards, sectional times, dogs, trainers, tracks, breeding and weather for Great Britain, Ireland and Australia.

[Website](https://greyhoundapi.com) · [Documentation](https://greyhoundapi.com/documentation) · [Get a free key](https://greyhoundapi.com) · [Plans](https://greyhoundapi.com/pricing) · [Support](https://greyhoundapi.com/support)

```csharp
using GreyhoundApi;

using var greyhounds = new GreyhoundClient("your key");

await foreach (var race in (await greyhounds.Results.YesterdayAsync(region: "GB")).AllAsync())
{
    var winner = race.Rows("result.positions").FirstOrDefault();
    Console.WriteLine($"{race.Text("track.name")}, {race.Int("distance_m")} metres: {winner.Text("dog_name")} in {winner.Number("run_time_s")}");
}
```

That runs on the free key.

## Contents

- [What the data covers](#what-the-data-covers)
- [Install](#install)
- [Quick start](#quick-start)
- [What the free key opens](#what-the-free-key-opens)
- [Recipes](#recipes): [every winner of a day](#every-winner-of-a-day) · [which trap wins](#which-trap-wins) · [a dog's form](#a-dogs-form) · [days off](#days-off) · [trainers](#trainers) · [sires](#sires) · [find races](#find-races) · [keep a copy up to date](#keep-a-copy-up-to-date)
- [Every endpoint](#every-endpoint)
- [Paging](#paging)
- [Errors](#errors)
- [Limits and retries](#limits-and-retries)
- [Settings](#settings)
- [Questions](#questions)

## What the data covers

| | |
|---|---|
| **Results** | Great Britain from 2012, Ireland from 1999 and Australia from 1990 |
| **Racecards** | Today and the hours ahead, with withdrawals and reserves as they are seen |
| **Times** | Run times, sectionals and distances beaten |
| **Dogs** | Every run on record, trials, breeding, and what comes next |
| **Trainers and owners** | Runners, results and records |
| **Tracks** | Trap records at each distance, the going and the weather |
| **Breeding** | Sires and dams, and how their offspring run |
| **Prices** | Starting prices and exchange prices |

Not every figure is recorded everywhere. Older years hold fewer than recent ones, going is published in Great Britain only, and sire and dam figures cover British and recent Irish racing.

## Install

In your project's folder, put the client in a folder next to it and add a reference:

```bash
git clone --branch v1.0.0 https://github.com/GreyhoundAPI/csharp-sdk ../greyhoundapi
dotnet add reference ../greyhoundapi/src/GreyhoundApi/GreyhoundApi.csproj
```

.NET 8 or newer. The client uses the standard library and nothing else, so it brings no packages with it.

## Quick start

1. Get a [free key](https://greyhoundapi.com). No card is needed.
2. Set it as `GREYHOUNDAPI_KEY`, or pass it to `new GreyhoundClient("your key")`.
3. Ask for something:

```csharp
using GreyhoundApi;

using var greyhounds = new GreyhoundClient();

foreach (var track in (await greyhounds.Tracks.ListAsync(region: "GB")).Rows)
{
    Console.WriteLine($"{track.Text("track_id")} {track.Text("name")}");
}
```

One client is enough for a whole program, and many tasks can use it at once. An answer holds the data, and also tells you about the call. A dot in a name goes inside: `Text("track.name")`. A field that is missing, or that is not known, is `null`:

```csharp
var romford = await greyhounds.Tracks.GetAsync(3423913378);
Console.WriteLine(romford.Row.Text("name"));             // Romford
Console.WriteLine(romford.Row.Value("distances"));       // any part of it as JSON
Console.WriteLine(romford.Meta);                         // paging, and notes on the answer
Console.WriteLine(greyhounds.Limits.Remaining);          // calls left this minute
```

What a call must have goes first. Everything else is a named argument: `region: "GB", limit: 20`. A day can be text, a `DateOnly` or a `DateTime`, and a time also a `DateTimeOffset`.

Ids can be larger than an `int` holds. Read them with `Text` or `Long`, and give them as a number or as text.

To read an answer into a type of your own, `dog_id` becomes `DogId` by itself:

```csharp
var found = await greyhounds.Dogs.SearchAsync(name: "Miami Yeats", limit: 10);
foreach (var d in found.As<List<Dog>>()!)
{
    Console.WriteLine($"{d.DogId} {d.Name}, by {d.Sire} out of {d.Dam}");
}

record Dog(long DogId, string Name, string? Sire, string? Dam);
```

There are more ready-to-run programs in [`examples/`](examples).

## What the free key opens

13 of the 69 endpoints here, marked **Free** in [the table below](#every-endpoint). It reads yesterday's racing at every track.

A call your plan does not reach throws `UpgradeRequiredException`.

## Recipes

### Every winner of a day

```csharp
var day = await greyhounds.Results.YesterdayAsync(region: "IE");
await foreach (var race in day.AllAsync())
{
    foreach (var dog in race.Rows("result.positions").Where(p => p.Int("position") == 1))
    {
        Console.WriteLine($"{race.Text("track.name")} race {race.Int("race_number")}: trap {dog.Int("trap")}, {dog.Text("dog_name")}, trained by {dog.Text("trainer.name")}");
    }
}
```

### Which trap wins

```csharp
// Every distance at Romford, on the free key
foreach (var distance in (await greyhounds.Tracks.StatsAsync(3423913378)).Row.Rows("trap_stats"))
{
    var traps = distance.Rows("traps").Select(t => $"{t.Int("trap")}: {t.Number("win_pct")}%");
    Console.WriteLine($"{distance.Int("distance_m")} metres, {distance.Int("races")} races. {string.Join(", ", traps)}");
}

// Any question about the whole archive: 400 metres at Romford, by winning trap
foreach (var t in (await greyhounds.Results.BreakdownAsync("trap", trackId: 3423913378, distanceM: 400)).Rows)
{
    Console.WriteLine($"{t.Text("label")}: {t.Int("races")} races, {t.Number("share_pct")}%");
}

// Has a trap changed?
var history = await greyhounds.Tracks.TrapHistoryAsync(3423913378, 400);
foreach (var t in history.Row.Rows("traps"))
{
    Console.WriteLine($"trap {t.Int("trap")}: {t.Text("verdict")} {t.Text("direction")}");
}
```

### A dog's form

```csharp
var dog = (await greyhounds.Dogs.SearchAsync(name: "Miami Yeats")).Rows[0];
var id = dog.Text("dog_id")!;
await foreach (var run in (await greyhounds.Dogs.FormAsync(id)).AllAsync())
{
    Console.WriteLine($"{run.Text("date_local")} {run.Text("track")}, {run.Int("distance_m")} metres, trap {run.Int("trap")}: {run.Text("position") ?? "-"} in {run.Number("run_time_s")}");
}

Console.WriteLine((await greyhounds.Dogs.TrendAsync(id)).Row.Part("trend"));      // quicker or slower?
```

### Days off

```csharp
// Do dogs run worse after a break? Every British race of the last 12 months
foreach (var x in (await greyhounds.Results.BreakdownAsync("layoff", region: "GB", span: "365")).Rows)
{
    Console.WriteLine($"{x.Text("label")}: {x.Int("won")} of {x.Int("ran")}, {x.Number("win_pct")}%");
}
```

### Trainers

```csharp
var trainer = (await greyhounds.Trainers.SearchAsync("wiley")).Rows[0].Text("trainer_id")!;
foreach (var t in (await greyhounds.Trainers.StatsAsync(trainer, months: 12)).Row.Rows("by_track"))
{
    Console.WriteLine($"{t.Text("track")}: {t.Int("wins")} of {t.Int("runs")}, {t.Number("win_pct")}%");
}

foreach (var r in (await greyhounds.Trainers.RunnersAsync(trainer)).Rows)
{
    Console.WriteLine($"{r.Text("scheduled_start.local")} {r.Text("track")}, trap {r.Int("trap")}: {r.Text("dog_name")}");
}
```

### Sires

```csharp
foreach (var s in (await greyhounds.Sires.ListAsync(sort: "win_pct", minRuns: 1000, active: true, limit: 10)).Rows)
{
    Console.WriteLine($"{s.Text("name")}: {s.Int("runs")} runs, {s.Number("win_pct")}%");
}
```

### Find races

```csharp
var races = await greyhounds.Races.ListAsync(region: "GB", trackId: 3423913378, distanceM: 400, dateFrom: "2026-11-01", dateTo: "2026-11-30");
await foreach (var r in races.AllAsync(max: 100))
{
    Console.WriteLine($"{r.Text("race_id")} {r.Text("scheduled_start.local")} {r.Text("grade")}: {r.Text("status")}");
}
```

### Keep a copy up to date

```csharp
var last = DateTimeOffset.UtcNow.AddHours(-1);      // when you last asked
await foreach (var r in (await greyhounds.Races.ListAsync(updatedSince: last)).AllAsync())
{
    Console.WriteLine($"{r.Text("race_id")} {r.Text("status")}");      // into your own database here
}
```

## Every endpoint

Each endpoint links to its own page in the documentation, with every parameter. **Race Day** and **Live** are open from that plan up, and Live Plus opens everything.

### Results

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Results.YesterdayAsync` | [`GET /v1/results/yesterday`](https://greyhoundapi.com/documentation/results-yesterday) | Every race run yesterday, newest first, with the finishing order, prices and times | Free |
| `Results.TodayAsync` | [`GET /v1/results/today`](https://greyhoundapi.com/documentation/results-today) | Every race finished today, newest first | Race Day |
| `Results.LatestAsync` | [`GET /v1/results/latest`](https://greyhoundapi.com/documentation/latest-results) | Results in the order they arrived, for keeping a copy up to date | Race Day |
| `Results.SearchAsync` | [`GET /v1/results`](https://greyhoundapi.com/documentation/search-results) | Results by date, country, track, grade, distance, dog, trainer, winning trap, going and more | Live |
| `Results.BreakdownAsync` | [`GET /v1/results/breakdown`](https://greyhoundapi.com/documentation/results-breakdown) | Every race counted one way: by winning trap, price, going, month, track, distance, days off and more | Live |

### Racecards

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Racecards.TodayAsync` | [`GET /v1/racecards/today`](https://greyhoundapi.com/documentation/racecards-today) | Every card of today, with its runners | Race Day |
| `Racecards.UpcomingAsync` | [`GET /v1/racecards/upcoming`](https://greyhoundapi.com/documentation/racecards-upcoming) | The races of the next hours | Race Day |

### Races

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Races.ListAsync` | [`GET /v1/races`](https://greyhoundapi.com/documentation/list-races) | Races by date, country, track, grade, distance or status, or those changed since a time | Free |
| `Races.GetAsync` | [`GET /v1/races/{race_id}`](https://greyhoundapi.com/documentation/get-race) | One race in full: the track, grade, distance, going, runners and result | Free |
| `Races.RunnersAsync` | [`GET /v1/races/{race_id}/runners`](https://greyhoundapi.com/documentation/race-runners) | Only the runners of one race, with breeding, trainers, weights and times | Free |
| `Races.ResultAsync` | [`GET /v1/races/{race_id}/result`](https://greyhoundapi.com/documentation/race-result) | The finishing order of one race, with sectionals, times, distances beaten and dividends | Race Day |
| `Races.StatusAsync` | [`GET /v1/races/{race_id}/status`](https://greyhoundapi.com/documentation/race-status) | Where a race stands: scheduled, off, complete, void or abandoned | Race Day |
| `Races.ChangesAsync` | [`GET /v1/races/{race_id}/changes`](https://greyhoundapi.com/documentation/race-changes) | Every change to a card or a result, oldest first: withdrawals, reserves, traps and corrections | Race Day |
| `Races.WeatherAsync` | [`GET /v1/races/{race_id}/weather`](https://greyhoundapi.com/documentation/race-weather) | The weather at the track in the hour of the race, and the rain before it | Live |
| `Races.NextRunsAsync` | [`GET /v1/races/{race_id}/next-runs`](https://greyhoundapi.com/documentation/race-next-runs) | How the dogs of one race have run since, and whether more of them won than is usual | Live |
| `Races.FormAsync` | [`GET /v1/races/{race_id}/form`](https://greyhoundapi.com/documentation/race-form) | The card with the latest runs of every dog | Live Plus |
| `Races.FieldAsync` | [`GET /v1/races/{race_id}/field`](https://greyhoundapi.com/documentation/race-field) | The whole field side by side: record here, record in the grade, days off and the draw | Live Plus |
| `Races.PaceAsync` | [`GET /v1/races/{race_id}/pace`](https://greyhoundapi.com/documentation/race-pace) | The early speed of each runner at this track and distance | Live Plus |
| `Races.ConditionsAsync` | [`GET /v1/races/{race_id}/conditions`](https://greyhoundapi.com/documentation/race-conditions) | How each trap does at this track and distance, and what a winning time looks like | Live Plus |
| `Races.AnalysisAsync` | [`GET /v1/races/{race_id}/analysis`](https://greyhoundapi.com/documentation/race-analysis) | Conditions and early speed in one answer | Live Plus |
| `Races.PrecedentsAsync` | [`GET /v1/races/{race_id}/precedents`](https://greyhoundapi.com/documentation/race-precedents) | Earlier races run under the same conditions, and what happened in them | Live Plus |
| `Races.CommentsAsync` | [`GET /v1/races/{race_id}/comments`](https://greyhoundapi.com/documentation/race-comments) | How each dog ran, as events and as one line | Live Plus |
| `Races.WriteupAsync` | [`GET /v1/races/{race_id}/writeup`](https://greyhoundapi.com/documentation/race-writeup) | The written preview and report of a race, with a line for every runner | Live Plus |

### Meetings

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Meetings.ListAsync` | [`GET /v1/meetings`](https://greyhoundapi.com/documentation/list-meetings) | Meetings by day, country or track | Live |
| `Meetings.TodayAsync` | [`GET /v1/meetings/today`](https://greyhoundapi.com/documentation/meetings-today) | The meetings of today, each with its races | Live |
| `Meetings.CalendarAsync` | [`GET /v1/meetings/calendar`](https://greyhoundapi.com/documentation/meetings-calendar) | Which tracks raced on which days | Live |
| `Meetings.GetAsync` | [`GET /v1/meetings/{meeting_id}`](https://greyhoundapi.com/documentation/get-meeting) | One meeting and every race on it | Live |
| `Meetings.AnalysisAsync` | [`GET /v1/meetings/{meeting_id}/analysis`](https://greyhoundapi.com/documentation/meeting-analysis) | A whole meeting as one: how fast the track ran beside its usual times | Live Plus |

### Dogs

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Dogs.SearchAsync` | [`GET /v1/dogs/search`](https://greyhoundapi.com/documentation/search-dogs) | Dogs by name, sire, dam or sex | Live |
| `Dogs.GetAsync` | [`GET /v1/dogs/{dog_id}`](https://greyhoundapi.com/documentation/get-dog) | One dog: breeding, colour and career | Live |
| `Dogs.FormAsync` | [`GET /v1/dogs/{dog_id}/form`](https://greyhoundapi.com/documentation/dog-form) | Every run of a dog, newest first | Live |
| `Dogs.TrialsAsync` | [`GET /v1/dogs/{dog_id}/trials`](https://greyhoundapi.com/documentation/dog-trials) | The trials of a dog, newest first | Live |
| `Dogs.EntriesAsync` | [`GET /v1/dogs/{dog_id}/entries`](https://greyhoundapi.com/documentation/dog-entries) | Where a dog runs next | Live |
| `Dogs.HeadToHeadAsync` | [`GET /v1/dogs/{dog_id}/head-to-head/{rival_id}`](https://greyhoundapi.com/documentation/dog-head-to-head) | Every race two dogs have run in together, and who finished ahead | Live |
| `Dogs.StatsAsync` | [`GET /v1/dogs/{dog_id}/stats`](https://greyhoundapi.com/documentation/dog-stats) | A dog's record split by distance, trap, track, grade, going and trainer | Live Plus |
| `Dogs.TrendAsync` | [`GET /v1/dogs/{dog_id}/trend`](https://greyhoundapi.com/documentation/dog-trend) | Whether a dog is getting quicker or slower, each run beside what is usual for the race | Live Plus |
| `Dogs.LayoffAsync` | [`GET /v1/dogs/{dog_id}/layoff`](https://greyhoundapi.com/documentation/dog-layoff) | How a dog runs after a break, beside how dogs in general do | Live Plus |
| `Dogs.PaceAsync` | [`GET /v1/dogs/{dog_id}/pace`](https://greyhoundapi.com/documentation/dog-pace) | How a dog runs a race: its place at the first bend beside its place at the end | Live Plus |
| `Dogs.PricesAsync` | [`GET /v1/dogs/{dog_id}/prices`](https://greyhoundapi.com/documentation/dog-prices) | The prices of a dog, run by run | Live |

### Trainers

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Trainers.SearchAsync` | [`GET /v1/trainers/search`](https://greyhoundapi.com/documentation/search-trainers) | Trainers by name | Live |
| `Trainers.GetAsync` | [`GET /v1/trainers/{trainer_id}`](https://greyhoundapi.com/documentation/get-trainer) | One trainer, with runners and wins over the last 12 months | Live |
| `Trainers.RunnersAsync` | [`GET /v1/trainers/{trainer_id}/runners`](https://greyhoundapi.com/documentation/trainer-runners) | Every coming runner of a trainer | Live |
| `Trainers.ResultsAsync` | [`GET /v1/trainers/{trainer_id}/results`](https://greyhoundapi.com/documentation/trainer-results) | The results of a trainer, newest first | Live |
| `Trainers.StatsAsync` | [`GET /v1/trainers/{trainer_id}/stats`](https://greyhoundapi.com/documentation/trainer-stats) | A trainer's record split by track, distance, trap and grade | Live Plus |

### Owners

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Owners.SearchAsync` | [`GET /v1/owners/search`](https://greyhoundapi.com/documentation/search-owners) | Owners and syndicates by name | Live |
| `Owners.GetAsync` | [`GET /v1/owners/{owner_id}`](https://greyhoundapi.com/documentation/get-owner) | One owner: the dogs, their coming races and their results | Live |
| `Owners.StatsAsync` | [`GET /v1/owners/{owner_id}/stats`](https://greyhoundapi.com/documentation/owner-stats) | An owner's record by track, distance, trap, grade and trainer | Live Plus |

### Tracks

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Tracks.ListAsync` | [`GET /v1/tracks`](https://greyhoundapi.com/documentation/list-tracks) | Every track that raced in the last two weeks | Free |
| `Tracks.GetAsync` | [`GET /v1/tracks/{track_id}`](https://greyhoundapi.com/documentation/get-track) | One track: its distances, grades and place on the map | Free |
| `Tracks.RacesAsync` | [`GET /v1/tracks/{track_id}/races`](https://greyhoundapi.com/documentation/track-races) | The races at one track, by day and status | Free |
| `Tracks.StatsAsync` | [`GET /v1/tracks/{track_id}/stats`](https://greyhoundapi.com/documentation/track-stats) | How often each trap wins at each distance, and the track records | Free |
| `Tracks.TrapHistoryAsync` | [`GET /v1/tracks/{track_id}/trap-history`](https://greyhoundapi.com/documentation/track-trap-history) | Whether a trap wins more or less than it did, the last 90 days beside the year before | Live |

### Sires

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Sires.ListAsync` | [`GET /v1/sires`](https://greyhoundapi.com/documentation/list-sires) | Sires by name, or sorted by runs, wins, early pace and more | Live |
| `Sires.StatsAsync` | [`GET /v1/sires/{sire_id}/stats`](https://greyhoundapi.com/documentation/sire-stats) | How the offspring of a sire run | Live Plus |
| `Sires.ProgenyAsync` | [`GET /v1/sires/{sire_id}/progeny`](https://greyhoundapi.com/documentation/sire-progeny) | Every offspring of a sire, with its career | Live |

### Dams

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Dams.ListAsync` | [`GET /v1/dams`](https://greyhoundapi.com/documentation/list-dams) | Dams by name, or sorted by runs, wins, early pace and more | Live |
| `Dams.StatsAsync` | [`GET /v1/dams/{dam_id}/stats`](https://greyhoundapi.com/documentation/dam-stats) | How the offspring of a dam run | Live Plus |
| `Dams.ProgenyAsync` | [`GET /v1/dams/{dam_id}/progeny`](https://greyhoundapi.com/documentation/dam-progeny) | Every offspring of a dam, with its career | Live |

### Prices

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Prices.RaceAsync` | [`GET /v1/races/{race_id}/market`](https://greyhoundapi.com/documentation/race-market) | The starting price of every runner, with the last prices before the start | Race Day |
| `Prices.HistoryAsync` | [`GET /v1/races/{race_id}/market/history`](https://greyhoundapi.com/documentation/race-market-history) | The price of every runner through the last three minutes before the start | Live |
| `Prices.NowAsync` | [`GET /v1/markets`](https://greyhoundapi.com/documentation/markets) | The prices of every runner in the races about to start | Race Day |

### Previews and reports

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Writeups.UpcomingAsync` | [`GET /v1/writeups/upcoming`](https://greyhoundapi.com/documentation/writeups-upcoming) | Previews of the races about to run | Live Plus |
| `Writeups.ResultsAsync` | [`GET /v1/writeups/results`](https://greyhoundapi.com/documentation/writeups-results) | Reports of races already run | Live Plus |
| `Writeups.VocabularyAsync` | [`GET /v1/comments/vocabulary`](https://greyhoundapi.com/documentation/comments-vocabulary) | Every event a comment can hold, with its wording | Live Plus |

### What is held

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Reference.ValuesAsync` | [`GET /v1/reference`](https://greyhoundapi.com/documentation/reference) | The codes and what they mean: grades, countries, goings and statuses | Free |
| `Reference.CoverageAsync` | [`GET /v1/coverage`](https://greyhoundapi.com/documentation/coverage) | Every track on a day: races carded, run, with a result and abandoned | Free |
| `Reference.ArchiveAsync` | [`GET /v1/archive`](https://greyhoundapi.com/documentation/archive) | How many races, dogs, trainers and tracks are held | Free |
| `Reference.StatusAsync` | [`GET /v1/status`](https://greyhoundapi.com/documentation/api-status) | How fresh the data is, by country | Free |

### Your key

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Account.UsageAsync` | [`GET /v1/usage`](https://greyhoundapi.com/documentation/usage) | What your key has used, and its limits | Free |

## Paging

Lists come a page at a time, up to 50 rows each. `Rows` gives the page you have. `AllAsync` goes through every page, each asked for as it is reached, and `TakeAsync` gives the first so many:

```csharp
var form = await greyhounds.Dogs.FormAsync(885873705);
Console.WriteLine(form.Rows.Count);                      // this page
Console.WriteLine((await form.TakeAsync(100)).Count);    // the last 100 runs

await foreach (var run in form.AllAsync())               // every run
{
    Console.WriteLine(run.Text("date_local"));
}
```

Each page is one call.

## Errors

Every exception extends `GreyhoundException`. Those the API sends are also an `ApiException`, with `Status`, `Code`, `RequestId` and everything the API said in `Details`, such as `doc_url`, a link that explains it.

| Exception | When |
|---|---|
| `AuthenticationException` | No key, or one the API does not know |
| `UpgradeRequiredException` | The endpoint or the day is outside the plan |
| `NotFoundException` | Nothing has that id |
| `NoResultYetException` | The race has no result yet |
| `InvalidRequestException` | A parameter is missing, malformed or unknown; the message names it |
| `RateLimitException` | Too many calls this minute, and the retries ran out |
| `QuotaExceededException` | The calls the plan includes are spent |
| `ServerException` | Something went wrong on the API's side |
| `NoAnswerException` | No answer came back |

```csharp
try
{
    var race = await greyhounds.Races.GetAsync(3901045645);
    Console.WriteLine(race.Row.Text("track.name"));
}
catch (NotFoundException)
{
    Console.WriteLine("No such race");
}
catch (UpgradeRequiredException e)
{
    Console.WriteLine(e.Message);
}
catch (GreyhoundException e)
{
    Console.WriteLine($"Try again later: {e.Message}");      // anything else, a lost connection included
}
```

## Limits and retries

- Over the minute's limit, the client waits as long as the API asks, then tries again.
- Server errors and lost connections are tried twice more, with a growing wait.
- A spent quota, a bad request or a missing plan is thrown at once.
- `greyhounds.Limits` holds the limits from the last answer, and `greyhounds.Account.UsageAsync()` counts the calls of the day and the month.

The limits for each plan are on the [plans page](https://greyhoundapi.com/pricing).

## Settings

```csharp
var patient = new GreyhoundClient(options: new GreyhoundClientOptions
{
    Timeout = TimeSpan.FromSeconds(30),            // for one call
    MaxRetries = 2,
    MaxRetryDelay = TimeSpan.FromMinutes(1),       // a longer wait is an exception instead
    Handler = null,                                // your own HttpMessageHandler, for a proxy
});
Console.WriteLine(patient);
```

Any path can also be asked for directly:

```csharp
var form = await greyhounds.GetAsync("/v1/dogs/{dog_id}/form", new Dictionary<string, object?> { ["dog_id"] = 885873705 });
Console.WriteLine($"{form.Rows.Count} runs");
```

## Questions

**Is there a free greyhound racing API?** Yes. A [free key](https://greyhoundapi.com) reads yesterday's results at every track, with no card.

**Which countries does it cover?** Great Britain (`GB`), Ireland (`IE`) and Australia (`AU`).

**Is there a version for another language?** Yes: [Python, JavaScript, PHP and Go](https://github.com/GreyhoundAPI/sdk), and [R](https://github.com/GreyhoundAPI/r-sdk).

**Which fields does an answer have?** Each call's page in the [documentation](https://greyhoundapi.com/documentation) shows a real answer. Read it with `Text`, `Int`, `Long`, `Number` and `Bool`, or into a type of your own with `As`.

**Does it work in ASP.NET, Blazor and Unity?** It fits any program on .NET 8 or newer, so ASP.NET and Blazor on the server, yes. Register one client: `services.AddSingleton(new GreyhoundClient())`. In Blazor WebAssembly the key would reach every visitor, so ask from the server there. Unity does not run .NET 8.

**Can an AI assistant use it?** Yes. The API has its own [MCP server](https://greyhoundapi.com/mcp) for Claude and other assistants.

**Something is wrong or missing.** For the data or your account, use the [support page](https://greyhoundapi.com/support). For this client, open an [issue](https://github.com/GreyhoundAPI/csharp-sdk/issues).

## Licence

The code is MIT licensed, see [LICENSE](LICENSE). The data is under the [API's terms](https://greyhoundapi.com/terms).
