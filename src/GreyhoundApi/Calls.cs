namespace GreyhoundApi;

/// <summary>Races already run.</summary>
public sealed class ResultsCalls
{
    private readonly GreyhoundClient _client;

    internal ResultsCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/results/yesterday</c>: every race run yesterday, newest first, with the finishing order, prices and times. Plan: Free.</summary>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">A page by its number, in place of cursor.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> YesterdayAsync(string? region = null, Id? trackId = null, string? cursor = null, int? limit = null, int? page = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results/yesterday", new Dictionary<string, object?> { ["region"] = region, ["track_id"] = trackId, ["cursor"] = cursor, ["limit"] = limit, ["page"] = page }, cancel);

    /// <summary><c>GET /v1/results/today</c>: every race finished today, newest first. Plan: Race Day.</summary>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">A page by its number, in place of cursor.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TodayAsync(string? region = null, Id? trackId = null, string? cursor = null, int? limit = null, int? page = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results/today", new Dictionary<string, object?> { ["region"] = region, ["track_id"] = trackId, ["cursor"] = cursor, ["limit"] = limit, ["page"] = page }, cancel);

    /// <summary><c>GET /v1/results/latest</c>: results in the order they arrived, for keeping a copy up to date. Plan: Race Day.</summary>
    /// <param name="since">Only results received after a UTC time, as text such as 2026-01-31T19:00:00Z, a DateTimeOffset or a DateTime. Use freshness.results_received of the newest you have.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">A page by its number, in place of cursor.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LatestAsync(Moment? since = null, string? region = null, string? cursor = null, int? limit = null, int? page = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results/latest", new Dictionary<string, object?> { ["since"] = since, ["region"] = region, ["cursor"] = cursor, ["limit"] = limit, ["page"] = page }, cancel);

    /// <summary><c>GET /v1/results</c>: results by date, country, track, grade, distance, dog, trainer, winning trap, going and more. Plan: Live.</summary>
    /// <param name="ids">Up to 50 ids. Each one counts as a call.</param>
    /// <param name="dateFrom">The first day at the track, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="grade">A grade, such as A2, S1, D3 or OR.</param>
    /// <param name="distanceM">The distance in metres.</param>
    /// <param name="dogId">Only races this dog ran in.</param>
    /// <param name="trainerId">Only races with a runner of this trainer.</param>
    /// <param name="ownerId">Only races with a runner of this owner.</param>
    /// <param name="winnerTrap">Only races won from this trap, 1 to 8.</param>
    /// <param name="winnerSpMin">Only races whose winner started at this decimal price or longer.</param>
    /// <param name="winnerSpMax">Only races whose winner started at this decimal price or shorter.</param>
    /// <param name="going">Fast, slightly_fast, standard, slightly_slow or slow. Great Britain only.</param>
    /// <param name="winnerComment">Only races whose winner's comment has this event, such as slow_start. Writeups.VocabularyAsync lists them. Needs Live Plus.</param>
    /// <param name="commentPlace">With winnerComment, only where it happened here, such as bend_1. Needs Live Plus.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">A page by its number, in place of cursor.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(Ids? ids = null, Day? dateFrom = null, Day? dateTo = null, string? region = null, Id? trackId = null, string? grade = null, int? distanceM = null, Id? dogId = null, Id? trainerId = null, Id? ownerId = null, int? winnerTrap = null, double? winnerSpMin = null, double? winnerSpMax = null, string? going = null, string? winnerComment = null, string? commentPlace = null, string? cursor = null, int? limit = null, int? page = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results", new Dictionary<string, object?> { ["ids"] = ids, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["region"] = region, ["track_id"] = trackId, ["grade"] = grade, ["distance_m"] = distanceM, ["dog_id"] = dogId, ["trainer_id"] = trainerId, ["owner_id"] = ownerId, ["winner_trap"] = winnerTrap, ["winner_sp_min"] = winnerSpMin, ["winner_sp_max"] = winnerSpMax, ["going"] = going, ["winner_comment"] = winnerComment, ["comment_place"] = commentPlace, ["cursor"] = cursor, ["limit"] = limit, ["page"] = page }, cancel);

    /// <summary><c>GET /v1/results/breakdown</c>: every race counted one way: by winning trap, price, going, month, track, distance, days off and more. Plan: Live.</summary>
    /// <param name="by">Trap, price, going, favourite, month, track, distance, grade or runners to count races, and time_of_day, layoff, sex, last_run, runner_price or month_of_year to count runners.</param>
    /// <param name="span">30 for the last 30 days, 365 for the last 12 months, all for every race. all when left out.</param>
    /// <param name="monthFrom">The first month to count, as text such as 2026-01, in place of span.</param>
    /// <param name="monthTo">The last month to count, as text such as 2026-01.</param>
    /// <param name="withMonths">True also gives the races of each month, in Meta.Rows("months").</param>
    /// <param name="region">GB, AU or IE. Needed when there is no trackId.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="distanceM">The distance in metres.</param>
    /// <param name="going">Fast, slightly_fast, standard, slightly_slow or slow. Great Britain only.</param>
    /// <param name="runners">Only races with this many runners, 3 to 8.</param>
    /// <param name="grade">A family of grades by its letters: A counts A1 to A12.</param>
    /// <param name="winnerTrap">Look for races won from this trap: each row gains hits and hit_pct.</param>
    /// <param name="winnerPrice">Look for races whose winner started in this price band, such as odds_on or over_10_1.</param>
    /// <param name="favourite">True to look for races the favourite won, false for those it lost.</param>
    /// <param name="timeOfDay">Only runners in the morning, afternoon or evening.</param>
    /// <param name="layoff">Only runners so long after their last run: first_run, up_to_7, 8_to_14, 15_to_28, 29_to_60 or over_60 days.</param>
    /// <param name="sex">Only dog or only bitch.</param>
    /// <param name="lastRun">Only runners that won or were beaten last time, or none for a first run.</param>
    /// <param name="runnerPrice">Only runners that started in this price band.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> BreakdownAsync(string by, string? span = null, string? monthFrom = null, string? monthTo = null, bool? withMonths = null, string? region = null, Id? trackId = null, int? distanceM = null, string? going = null, int? runners = null, string? grade = null, int? winnerTrap = null, string? winnerPrice = null, bool? favourite = null, string? timeOfDay = null, string? layoff = null, string? sex = null, string? lastRun = null, string? runnerPrice = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results/breakdown", new Dictionary<string, object?> { ["by"] = by, ["span"] = span, ["month_from"] = monthFrom, ["month_to"] = monthTo, ["with_months"] = withMonths, ["region"] = region, ["track_id"] = trackId, ["distance_m"] = distanceM, ["going"] = going, ["runners"] = runners, ["grade"] = grade, ["winner_trap"] = winnerTrap, ["winner_price"] = winnerPrice, ["favourite"] = favourite, ["time_of_day"] = timeOfDay, ["layoff"] = layoff, ["sex"] = sex, ["last_run"] = lastRun, ["runner_price"] = runnerPrice }, cancel);
}

/// <summary>Races to come.</summary>
public sealed class RacecardsCalls
{
    private readonly GreyhoundClient _client;

    internal RacecardsCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/racecards/today</c>: every card of today, with its runners. Plan: Race Day.</summary>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="grade">A grade, such as A2, S1, D3 or OR.</param>
    /// <param name="distanceM">The distance in metres.</param>
    /// <param name="summary">True for the time, grade, distance, track and field size only, without the runners.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">A page by its number, in place of cursor.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TodayAsync(string? region = null, Id? trackId = null, string? grade = null, int? distanceM = null, bool? summary = null, string? cursor = null, int? limit = null, int? page = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/racecards/today", new Dictionary<string, object?> { ["region"] = region, ["track_id"] = trackId, ["grade"] = grade, ["distance_m"] = distanceM, ["summary"] = summary, ["cursor"] = cursor, ["limit"] = limit, ["page"] = page }, cancel);

    /// <summary><c>GET /v1/racecards/upcoming</c>: the races of the next hours. Plan: Race Day.</summary>
    /// <param name="hours">How many hours ahead, 1 to 48. 8 when left out.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="grade">A grade, such as A2, S1, D3 or OR.</param>
    /// <param name="dogId">Only races this dog runs in.</param>
    /// <param name="trainerId">Only races with a runner of this trainer.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">A page by its number, in place of cursor.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UpcomingAsync(int? hours = null, string? region = null, Id? trackId = null, string? grade = null, Ids? dogId = null, Id? trainerId = null, string? cursor = null, int? limit = null, int? page = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/racecards/upcoming", new Dictionary<string, object?> { ["hours"] = hours, ["region"] = region, ["track_id"] = trackId, ["grade"] = grade, ["dog_id"] = dogId, ["trainer_id"] = trainerId, ["cursor"] = cursor, ["limit"] = limit, ["page"] = page }, cancel);
}

/// <summary>One race, from every side.</summary>
public sealed class RacesCalls
{
    private readonly GreyhoundClient _client;

    internal RacesCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/races</c>: races by date, country, track, grade, distance or status, or those changed since a time. Plan: Free.</summary>
    /// <param name="ids">Up to 50 ids. Each one counts as a call.</param>
    /// <param name="dateFrom">The first day at the track, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="grade">A grade, such as A2, S1, D3 or OR.</param>
    /// <param name="distanceM">The distance in metres.</param>
    /// <param name="isHandicap">True for handicaps only, false for other races.</param>
    /// <param name="status">Scheduled, off, results_pending, complete, void or abandoned.</param>
    /// <param name="updatedSince">Only races whose card or result changed after a UTC time, as text such as 2026-01-31T19:00:00Z, a DateTimeOffset or a DateTime, oldest change first. Not with page.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">A page by its number, in place of cursor.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(Ids? ids = null, Day? dateFrom = null, Day? dateTo = null, string? region = null, Id? trackId = null, string? grade = null, int? distanceM = null, bool? isHandicap = null, string? status = null, Moment? updatedSince = null, string? cursor = null, int? limit = null, int? page = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races", new Dictionary<string, object?> { ["ids"] = ids, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["region"] = region, ["track_id"] = trackId, ["grade"] = grade, ["distance_m"] = distanceM, ["is_handicap"] = isHandicap, ["status"] = status, ["updated_since"] = updatedSince, ["cursor"] = cursor, ["limit"] = limit, ["page"] = page }, cancel);

    /// <summary><c>GET /v1/races/{race_id}</c>: one race in full: the track, grade, distance, going, runners and result. Plan: Free.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/runners</c>: only the runners of one race, with breeding, trainers, weights and times. Plan: Free.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> RunnersAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/runners", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/result</c>: the finishing order of one race, with sectionals, times, distances beaten and dividends. Plan: Race Day.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ResultAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/result", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/status</c>: where a race stands: scheduled, off, complete, void or abandoned. Plan: Race Day.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatusAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/status", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/changes</c>: every change to a card or a result, oldest first: withdrawals, reserves, traps and corrections. Plan: Race Day.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="since">Only what was seen after a UTC time, as text such as 2026-01-31T19:00:00Z, a DateTimeOffset or a DateTime.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ChangesAsync(Id raceId, Moment? since = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/changes", new Dictionary<string, object?> { ["race_id"] = raceId, ["since"] = since }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/weather</c>: the weather at the track in the hour of the race, and the rain before it. Plan: Live.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> WeatherAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/weather", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/next-runs</c>: how the dogs of one race have run since, and whether more of them won than is usual. Plan: Live.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="asOf">Count only runs before a UTC time, as text such as 2026-01-31T19:00:00Z, a DateTimeOffset or a DateTime. Now when left out.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> NextRunsAsync(Id raceId, Moment? asOf = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/next-runs", new Dictionary<string, object?> { ["race_id"] = raceId, ["as_of"] = asOf }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/form</c>: the card with the latest runs of every dog. Plan: Live Plus.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="runs">Runs for each dog, newest first, up to 12. 6 when left out.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FormAsync(Id raceId, int? runs = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/form", new Dictionary<string, object?> { ["race_id"] = raceId, ["runs"] = runs }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/field</c>: the whole field side by side: record here, record in the grade, days off and the draw. Plan: Live Plus.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FieldAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/field", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/pace</c>: the early speed of each runner at this track and distance. Plan: Live Plus.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PaceAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/pace", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/conditions</c>: how each trap does at this track and distance, and what a winning time looks like. Plan: Live Plus.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ConditionsAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/conditions", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/analysis</c>: conditions and early speed in one answer. Plan: Live Plus.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> AnalysisAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/analysis", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/precedents</c>: earlier races run under the same conditions, and what happened in them. Plan: Live Plus.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="limit">How many races, up to 50. 20 when left out.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PrecedentsAsync(Id raceId, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/precedents", new Dictionary<string, object?> { ["race_id"] = raceId, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/comments</c>: how each dog ran, as events and as one line. Plan: Live Plus.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CommentsAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/comments", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/writeup</c>: the written preview and report of a race, with a line for every runner. Plan: Live Plus.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> WriteupAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/writeup", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);
}

/// <summary>A day at a track.</summary>
public sealed class MeetingsCalls
{
    private readonly GreyhoundClient _client;

    internal MeetingsCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/meetings</c>: meetings by day, country or track. Plan: Live.</summary>
    /// <param name="date">A day at the track, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(Day? date = null, string? region = null, Id? trackId = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meetings", new Dictionary<string, object?> { ["date"] = date, ["region"] = region, ["track_id"] = trackId, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/meetings/today</c>: the meetings of today, each with its races. Plan: Live.</summary>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TodayAsync(string? region = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meetings/today", new Dictionary<string, object?> { ["region"] = region, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/meetings/calendar</c>: which tracks raced on which days. Plan: Live.</summary>
    /// <param name="dateFrom">The first day at the track, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CalendarAsync(Day? dateFrom = null, Day? dateTo = null, string? region = null, Id? trackId = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meetings/calendar", new Dictionary<string, object?> { ["date_from"] = dateFrom, ["date_to"] = dateTo, ["region"] = region, ["track_id"] = trackId, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/meetings/{meeting_id}</c>: one meeting and every race on it. Plan: Live.</summary>
    /// <param name="meetingId">A meeting id. Meetings.ListAsync lists them.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(Id meetingId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meetings/{meeting_id}", new Dictionary<string, object?> { ["meeting_id"] = meetingId }, cancel);

    /// <summary><c>GET /v1/meetings/{meeting_id}/analysis</c>: a whole meeting as one: how fast the track ran beside its usual times. Plan: Live Plus.</summary>
    /// <param name="meetingId">A meeting id. Meetings.ListAsync lists them.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> AnalysisAsync(Id meetingId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/meetings/{meeting_id}/analysis", new Dictionary<string, object?> { ["meeting_id"] = meetingId }, cancel);
}

/// <summary>Dogs: profile, form and figures.</summary>
public sealed class DogsCalls
{
    private readonly GreyhoundClient _client;

    internal DogsCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/dogs/search</c>: dogs by name, sire, dam or sex. Plan: Live.</summary>
    /// <param name="ids">Up to 50 ids. Each one counts as a call.</param>
    /// <param name="name">A name, or a part of it.</param>
    /// <param name="sire">The name of the sire.</param>
    /// <param name="dam">The name of the dam.</param>
    /// <param name="sex">D for dogs, b for bitches.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(Ids? ids = null, string? name = null, string? sire = null, string? dam = null, string? sex = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/search", new Dictionary<string, object?> { ["ids"] = ids, ["name"] = name, ["sire"] = sire, ["dam"] = dam, ["sex"] = sex, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}</c>: one dog: breeding, colour and career. Plan: Live.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(Id dogId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}", new Dictionary<string, object?> { ["dog_id"] = dogId }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}/form</c>: every run of a dog, newest first. Plan: Live.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FormAsync(Id dogId, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}/form", new Dictionary<string, object?> { ["dog_id"] = dogId, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}/trials</c>: the trials of a dog, newest first. Plan: Live.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TrialsAsync(Id dogId, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}/trials", new Dictionary<string, object?> { ["dog_id"] = dogId, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}/entries</c>: where a dog runs next. Plan: Live.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> EntriesAsync(Id dogId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}/entries", new Dictionary<string, object?> { ["dog_id"] = dogId }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}/head-to-head/{rival_id}</c>: every race two dogs have run in together, and who finished ahead. Plan: Live.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="rivalId">The id of the other dog.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> HeadToHeadAsync(Id dogId, Id rivalId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}/head-to-head/{rival_id}", new Dictionary<string, object?> { ["dog_id"] = dogId, ["rival_id"] = rivalId }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}/stats</c>: a dog's record split by distance, trap, track, grade, going and trainer. Plan: Live Plus.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="distanceM">The distance in metres.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(Id dogId, Id? trackId = null, int? distanceM = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}/stats", new Dictionary<string, object?> { ["dog_id"] = dogId, ["track_id"] = trackId, ["distance_m"] = distanceM }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}/trend</c>: whether a dog is getting quicker or slower, each run beside what is usual for the race. Plan: Live Plus.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="distanceM">The distance in metres.</param>
    /// <param name="window">How many recent runs to read, 4 to 40. 12 when left out.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TrendAsync(Id dogId, Id? trackId = null, int? distanceM = null, int? window = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}/trend", new Dictionary<string, object?> { ["dog_id"] = dogId, ["track_id"] = trackId, ["distance_m"] = distanceM, ["window"] = window }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}/layoff</c>: how a dog runs after a break, beside how dogs in general do. Plan: Live Plus.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LayoffAsync(Id dogId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}/layoff", new Dictionary<string, object?> { ["dog_id"] = dogId }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}/pace</c>: how a dog runs a race: its place at the first bend beside its place at the end. Plan: Live Plus.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PaceAsync(Id dogId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}/pace", new Dictionary<string, object?> { ["dog_id"] = dogId }, cancel);

    /// <summary><c>GET /v1/dogs/{dog_id}/prices</c>: the prices of a dog, run by run. Plan: Live.</summary>
    /// <param name="dogId">A dog id, such as 885873705.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PricesAsync(Id dogId, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dogs/{dog_id}/prices", new Dictionary<string, object?> { ["dog_id"] = dogId, ["cursor"] = cursor, ["limit"] = limit }, cancel);
}

/// <summary>Trainers: record, runners and results.</summary>
public sealed class TrainersCalls
{
    private readonly GreyhoundClient _client;

    internal TrainersCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/trainers/search</c>: trainers by name. Plan: Live.</summary>
    /// <param name="name">A name, or a part of it.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string name, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/search", new Dictionary<string, object?> { ["name"] = name, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}</c>: one trainer, with runners and wins over the last 12 months. Plan: Live.</summary>
    /// <param name="trainerId">A trainer id, such as 3519187170.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(Id trainerId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}", new Dictionary<string, object?> { ["trainer_id"] = trainerId }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}/runners</c>: every coming runner of a trainer. Plan: Live.</summary>
    /// <param name="trainerId">A trainer id, such as 3519187170.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> RunnersAsync(Id trainerId, string? region = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}/runners", new Dictionary<string, object?> { ["trainer_id"] = trainerId, ["region"] = region, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}/results</c>: the results of a trainer, newest first. Plan: Live.</summary>
    /// <param name="trainerId">A trainer id, such as 3519187170.</param>
    /// <param name="dateFrom">The first day at the track, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ResultsAsync(Id trainerId, Day? dateFrom = null, Day? dateTo = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}/results", new Dictionary<string, object?> { ["trainer_id"] = trainerId, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/trainers/{trainer_id}/stats</c>: a trainer's record split by track, distance, trap and grade. Plan: Live Plus.</summary>
    /// <param name="trainerId">A trainer id, such as 3519187170.</param>
    /// <param name="months">The last so many months, up to 60. 12 when left out.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(Id trainerId, int? months = null, Id? trackId = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/trainers/{trainer_id}/stats", new Dictionary<string, object?> { ["trainer_id"] = trainerId, ["months"] = months, ["track_id"] = trackId }, cancel);
}

/// <summary>Owners and syndicates.</summary>
public sealed class OwnersCalls
{
    private readonly GreyhoundClient _client;

    internal OwnersCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/owners/search</c>: owners and syndicates by name. Plan: Live.</summary>
    /// <param name="name">A name, or a part of it.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string name, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/search", new Dictionary<string, object?> { ["name"] = name, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/owners/{owner_id}</c>: one owner: the dogs, their coming races and their results. Plan: Live.</summary>
    /// <param name="ownerId">An owner id. Owners.SearchAsync finds them.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(Id ownerId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/{owner_id}", new Dictionary<string, object?> { ["owner_id"] = ownerId }, cancel);

    /// <summary><c>GET /v1/owners/{owner_id}/stats</c>: an owner's record by track, distance, trap, grade and trainer. Plan: Live Plus.</summary>
    /// <param name="ownerId">An owner id. Owners.SearchAsync finds them.</param>
    /// <param name="months">The last so many months, up to 60. 12 when left out.</param>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(Id ownerId, int? months = null, Id? trackId = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/owners/{owner_id}/stats", new Dictionary<string, object?> { ["owner_id"] = ownerId, ["months"] = months, ["track_id"] = trackId }, cancel);
}

/// <summary>Tracks, and what a track does to a race.</summary>
public sealed class TracksCalls
{
    private readonly GreyhoundClient _client;

    internal TracksCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/tracks</c>: every track that raced in the last two weeks. Plan: Free.</summary>
    /// <param name="ids">Up to 50 ids. Each one counts as a call.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(Ids? ids = null, string? region = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tracks", new Dictionary<string, object?> { ["ids"] = ids, ["region"] = region }, cancel);

    /// <summary><c>GET /v1/tracks/{track_id}</c>: one track: its distances, grades and place on the map. Plan: Free.</summary>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(Id trackId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tracks/{track_id}", new Dictionary<string, object?> { ["track_id"] = trackId }, cancel);

    /// <summary><c>GET /v1/tracks/{track_id}/races</c>: the races at one track, by day and status. Plan: Free.</summary>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="dateFrom">The first day at the track, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="dateTo">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="status">Scheduled, off, results_pending, complete, void or abandoned.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="page">A page by its number, in place of cursor.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> RacesAsync(Id trackId, Day? dateFrom = null, Day? dateTo = null, string? status = null, string? cursor = null, int? limit = null, int? page = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tracks/{track_id}/races", new Dictionary<string, object?> { ["track_id"] = trackId, ["date_from"] = dateFrom, ["date_to"] = dateTo, ["status"] = status, ["cursor"] = cursor, ["limit"] = limit, ["page"] = page }, cancel);

    /// <summary><c>GET /v1/tracks/{track_id}/stats</c>: how often each trap wins at each distance, and the track records. Plan: Free.</summary>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(Id trackId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tracks/{track_id}/stats", new Dictionary<string, object?> { ["track_id"] = trackId }, cancel);

    /// <summary><c>GET /v1/tracks/{track_id}/trap-history</c>: whether a trap wins more or less than it did, the last 90 days beside the year before. Plan: Live.</summary>
    /// <param name="trackId">A track id, such as 3423913378.</param>
    /// <param name="distanceM">The distance in metres.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TrapHistoryAsync(Id trackId, int distanceM, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/tracks/{track_id}/trap-history", new Dictionary<string, object?> { ["track_id"] = trackId, ["distance_m"] = distanceM }, cancel);
}

/// <summary>Sires and their offspring.</summary>
public sealed class SiresCalls
{
    private readonly GreyhoundClient _client;

    internal SiresCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/sires</c>: sires by name, or sorted by runs, wins, early pace and more. Plan: Live.</summary>
    /// <param name="name">A part of the name, two letters or more.</param>
    /// <param name="sort">Runs, offspring, active_offspring, wins, win_pct, place_pct, actual_vs_expected, early_pace_pct, debut_win_pct or last_run, highest first, or name. runs when left out.</param>
    /// <param name="minRuns">Only those whose offspring have at least this many runs. 100 when left out.</param>
    /// <param name="active">True for those with offspring that raced in the last 90 days.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(string? name = null, string? sort = null, int? minRuns = null, bool? active = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/sires", new Dictionary<string, object?> { ["name"] = name, ["sort"] = sort, ["min_runs"] = minRuns, ["active"] = active, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/sires/{sire_id}/stats</c>: how the offspring of a sire run. Plan: Live Plus.</summary>
    /// <param name="sireId">A sire id. Sires.ListAsync lists them.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(Id sireId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/sires/{sire_id}/stats", new Dictionary<string, object?> { ["sire_id"] = sireId }, cancel);

    /// <summary><c>GET /v1/sires/{sire_id}/progeny</c>: every offspring of a sire, with its career. Plan: Live.</summary>
    /// <param name="sireId">A sire id. Sires.ListAsync lists them.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ProgenyAsync(Id sireId, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/sires/{sire_id}/progeny", new Dictionary<string, object?> { ["sire_id"] = sireId, ["cursor"] = cursor, ["limit"] = limit }, cancel);
}

/// <summary>Dams and their offspring.</summary>
public sealed class DamsCalls
{
    private readonly GreyhoundClient _client;

    internal DamsCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/dams</c>: dams by name, or sorted by runs, wins, early pace and more. Plan: Live.</summary>
    /// <param name="name">A part of the name, two letters or more.</param>
    /// <param name="sort">Runs, offspring, active_offspring, wins, win_pct, place_pct, actual_vs_expected, early_pace_pct, debut_win_pct or last_run, highest first, or name. runs when left out.</param>
    /// <param name="minRuns">Only those whose offspring have at least this many runs. 100 when left out.</param>
    /// <param name="active">True for those with offspring that raced in the last 90 days.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(string? name = null, string? sort = null, int? minRuns = null, bool? active = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dams", new Dictionary<string, object?> { ["name"] = name, ["sort"] = sort, ["min_runs"] = minRuns, ["active"] = active, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/dams/{dam_id}/stats</c>: how the offspring of a dam run. Plan: Live Plus.</summary>
    /// <param name="damId">A dam id. Dams.ListAsync lists them.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatsAsync(Id damId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dams/{dam_id}/stats", new Dictionary<string, object?> { ["dam_id"] = damId }, cancel);

    /// <summary><c>GET /v1/dams/{dam_id}/progeny</c>: every offspring of a dam, with its career. Plan: Live.</summary>
    /// <param name="damId">A dam id. Dams.ListAsync lists them.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ProgenyAsync(Id damId, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/dams/{dam_id}/progeny", new Dictionary<string, object?> { ["dam_id"] = damId, ["cursor"] = cursor, ["limit"] = limit }, cancel);
}

/// <summary>Starting prices and exchange prices.</summary>
public sealed class PricesCalls
{
    private readonly GreyhoundClient _client;

    internal PricesCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/races/{race_id}/market</c>: the starting price of every runner, with the last prices before the start. Plan: Race Day.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> RaceAsync(Id raceId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/market", new Dictionary<string, object?> { ["race_id"] = raceId }, cancel);

    /// <summary><c>GET /v1/races/{race_id}/market/history</c>: the price of every runner through the last three minutes before the start. Plan: Live.</summary>
    /// <param name="raceId">A race id, such as 3901045645.</param>
    /// <param name="secondsBeforeOff">Only the price so many seconds before the start, 0 to 3600. Not with from, to or cursor.</param>
    /// <param name="dogId">Only this dog.</param>
    /// <param name="from">Readings from a UTC time, as text such as 2026-01-31T19:00:00Z, a DateTimeOffset or a DateTime.</param>
    /// <param name="to">Readings up to a UTC time, as text such as 2026-01-31T19:00:00Z, a DateTimeOffset or a DateTime.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Readings a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> HistoryAsync(Id raceId, int? secondsBeforeOff = null, Id? dogId = null, Moment? from = null, Moment? to = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/races/{race_id}/market/history", new Dictionary<string, object?> { ["race_id"] = raceId, ["seconds_before_off"] = secondsBeforeOff, ["dog_id"] = dogId, ["from"] = from, ["to"] = to, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/markets</c>: the prices of every runner in the races about to start. Plan: Race Day.</summary>
    /// <param name="minutesToOff">Races that start within so many minutes, 1 to 60. 5 when no ids are given.</param>
    /// <param name="ids">Up to 50 ids. Each one counts as a call.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="changedSince">Only races with newer prices than a UTC time, as text such as 2026-01-31T19:00:00Z, a DateTimeOffset or a DateTime. Use Meta.Text("last_update") of the last answer.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> NowAsync(int? minutesToOff = null, Ids? ids = null, string? region = null, Moment? changedSince = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/markets", new Dictionary<string, object?> { ["minutes_to_off"] = minutesToOff, ["ids"] = ids, ["region"] = region, ["changed_since"] = changedSince, ["cursor"] = cursor, ["limit"] = limit }, cancel);
}

/// <summary>Previews and reports.</summary>
public sealed class WriteupsCalls
{
    private readonly GreyhoundClient _client;

    internal WriteupsCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/writeups/upcoming</c>: previews of the races about to run. Plan: Live Plus.</summary>
    /// <param name="hours">How many hours ahead, 1 to 48. 24 when left out.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UpcomingAsync(int? hours = null, string? region = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/writeups/upcoming", new Dictionary<string, object?> { ["hours"] = hours, ["region"] = region, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/writeups/results</c>: reports of races already run. Plan: Live Plus.</summary>
    /// <param name="hours">How many hours back, 1 to 168. 24 when left out. Not with date.</param>
    /// <param name="date">Every race run on this day, in place of hours.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="cursor">Meta.Text("next_cursor") of the last answer. AllAsync does this for you.</param>
    /// <param name="limit">Rows a page, up to 50.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ResultsAsync(int? hours = null, Day? date = null, string? region = null, string? cursor = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/writeups/results", new Dictionary<string, object?> { ["hours"] = hours, ["date"] = date, ["region"] = region, ["cursor"] = cursor, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/comments/vocabulary</c>: every event a comment can hold, with its wording. Plan: Live Plus.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> VocabularyAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/comments/vocabulary", null, cancel);
}

/// <summary>What is held, and what the codes mean.</summary>
public sealed class ReferenceCalls
{
    private readonly GreyhoundClient _client;

    internal ReferenceCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/reference</c>: the codes and what they mean: grades, countries, goings and statuses. Plan: Free.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ValuesAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/reference", null, cancel);

    /// <summary><c>GET /v1/coverage</c>: every track on a day: races carded, run, with a result and abandoned. Plan: Free.</summary>
    /// <param name="date">A day, from 1 December 2022 to tomorrow. Today when left out.</param>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CoverageAsync(Day? date = null, string? region = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/coverage", new Dictionary<string, object?> { ["date"] = date, ["region"] = region }, cancel);

    /// <summary><c>GET /v1/archive</c>: how many races, dogs, trainers and tracks are held. Plan: Free.</summary>
    /// <param name="region">GB, AU or IE.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ArchiveAsync(string? region = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/archive", new Dictionary<string, object?> { ["region"] = region }, cancel);

    /// <summary><c>GET /v1/status</c>: how fresh the data is, by country. Plan: Free.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatusAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/status", null, cancel);
}

/// <summary>What your key has used.</summary>
public sealed class AccountCalls
{
    private readonly GreyhoundClient _client;

    internal AccountCalls(GreyhoundClient client) => _client = client;

    /// <summary><c>GET /v1/usage</c>: what your key has used, and its limits. Plan: Free.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UsageAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/usage", null, cancel);
}
