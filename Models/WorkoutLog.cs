using System.Text.Json.Serialization;

namespace PtTracker.Models;

/// <summary>One logged set. Short JSON names match the original tracker so backups stay compatible.</summary>
public sealed class SetEntry
{
    /// <summary>Weight in kg (as typed).</summary>
    [JsonPropertyName("a")] public string? A { get; set; }
    /// <summary>Reps or seconds (as typed).</summary>
    [JsonPropertyName("b")] public string? B { get; set; }
    /// <summary>Set ticked as done.</summary>
    [JsonPropertyName("d")] public bool D { get; set; }
}

/// <summary>One day's workout for one session. Id is "yyyy-MM-dd_sessionKey".</summary>
public sealed class WorkoutLog
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("date")] public string Date { get; set; } = "";
    [JsonPropertyName("sess")] public string Sess { get; set; } = "";
    [JsonPropertyName("week")] public int Week { get; set; }
    [JsonPropertyName("warm")] public List<int> Warm { get; set; } = [];
    [JsonPropertyName("sets")] public Dictionary<string, List<SetEntry?>> Sets { get; set; } = [];
    [JsonPropertyName("note")] public string? Note { get; set; }
    [JsonPropertyName("done")] public bool Done { get; set; }
    /// <summary>Last change, Unix milliseconds. Used to pick the newer copy on import.</summary>
    [JsonPropertyName("at")] public long At { get; set; }
}

public sealed class UiState
{
    [JsonPropertyName("sess")] public string Sess { get; set; } = "full";
    [JsonPropertyName("week")] public int Week { get; set; }
}

public sealed class Backup
{
    [JsonPropertyName("version")] public int Version { get; set; } = 1;
    [JsonPropertyName("exportedAt")] public string ExportedAt { get; set; } = "";
    [JsonPropertyName("logs")] public Dictionary<string, WorkoutLog> Logs { get; set; } = [];
}

[JsonSourceGenerationOptions(
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString,
    PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(Dictionary<string, WorkoutLog>))]
[JsonSerializable(typeof(WorkoutLog))]
[JsonSerializable(typeof(UiState))]
[JsonSerializable(typeof(Backup))]
public partial class PtJson : JsonSerializerContext;
