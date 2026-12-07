using System.Text.Json;
using Microsoft.JSInterop;
using PtTracker.Models;

namespace PtTracker.Services;

/// <summary>
/// Keeps workout logs and UI state in the browser's localStorage on this device.
/// Uses the same keys and shape as the original tracker ("pt-logs", "pt-ui").
/// </summary>
public sealed class LogStore(IJSRuntime js)
{
    private const string LogsKey = "pt-logs";
    private const string UiKey = "pt-ui";

    public Dictionary<string, WorkoutLog> Logs { get; private set; } = [];
    public UiState Ui { get; private set; } = new();

    public async Task LoadAsync()
    {
        Logs = Deserialize(await js.InvokeAsync<string?>("pt.get", LogsKey), PtJson.Default.DictionaryStringWorkoutLog) ?? [];
        Ui = Deserialize(await js.InvokeAsync<string?>("pt.get", UiKey), PtJson.Default.UiState) ?? new();
        if (Plan.Find(Ui.Sess) is null) Ui.Sess = Plan.Sessions[0].Key;
        Ui.Week = Math.Clamp(Ui.Week, 0, Plan.Weeks.Count - 1);
    }

    public ValueTask SaveLogsAsync() =>
        js.InvokeVoidAsync("pt.set", LogsKey, JsonSerializer.Serialize(Logs, PtJson.Default.DictionaryStringWorkoutLog));

    public ValueTask SaveUiAsync() =>
        js.InvokeVoidAsync("pt.set", UiKey, JsonSerializer.Serialize(Ui, PtJson.Default.UiState));

    public static WorkoutLog Clone(WorkoutLog log) =>
        JsonSerializer.Deserialize(JsonSerializer.Serialize(log, PtJson.Default.WorkoutLog), PtJson.Default.WorkoutLog)!;

    public string ExportJson() => JsonSerializer.Serialize(
        new Backup { ExportedAt = DateTime.UtcNow.ToString("o"), Logs = Logs }, PtJson.Default.Backup);

    /// <summary>
    /// Merges a backup into this device. A workout already here is replaced only when the
    /// backup's copy was changed more recently. Accepts this app's backup file or a bare
    /// "pt-logs" object from the original tracker.
    /// </summary>
    public async Task<(int Added, int Updated, int Kept)> ImportAsync(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var logsEl = root.TryGetProperty("logs", out var l) ? l : root;
        var incoming = logsEl.Deserialize(PtJson.Default.DictionaryStringWorkoutLog)
            ?? throw new JsonException("No workouts found in that file.");

        int added = 0, updated = 0, kept = 0;
        foreach (var (key, log) in incoming)
        {
            if (log is null || string.IsNullOrEmpty(log.Date)) continue;
            if (string.IsNullOrEmpty(log.Id)) log.Id = key;
            if (!Logs.TryGetValue(log.Id, out var mine)) { Logs[log.Id] = log; added++; }
            else if (log.At > mine.At) { Logs[log.Id] = log; updated++; }
            else kept++;
        }
        await SaveLogsAsync();
        return (added, updated, kept);
    }

    private static T? Deserialize<T>(string? json, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> info)
    {
        if (string.IsNullOrWhiteSpace(json)) return default;
        try { return JsonSerializer.Deserialize(json, info); }
        catch (JsonException) { return default; }
    }
}
