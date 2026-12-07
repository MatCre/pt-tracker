namespace PtTracker.Models;

/// <summary>One week of the 4-week block: target effort, coaching tip and colour.</summary>
public sealed record WeekInfo(string Rpe, string Tip, string ColorVar);

/// <summary>A warm-up drill: name, dose and how-to.</summary>
public sealed record WarmUp(string Name, string Dose, string How);

/// <summary>
/// An exercise in a session. Weeks holds the "SETSxREPS" target for weeks 1-4.
/// Unit: "kg" (weight + reps), "s" (seconds) or "bw" (bodyweight reps).
/// </summary>
public sealed record Exercise(
    string Id,
    string Name,
    string Unit,
    string[] Weeks,
    string How,
    int RestSeconds,
    string? Note = null,
    bool PerSide = false,
    IReadOnlyDictionary<int, string>? WeekNotes = null);

public sealed record Session(string Key, string Name, string Sub, string WarmNote, IReadOnlyList<WarmUp> Warm, IReadOnlyList<Exercise> Exercises);

/// <summary>
/// The PT plan (sheet dated 30 Nov). Edit this file to change exercises, sets, reps or rest times.
/// Keep exercise Ids stable: your logged history is keyed by them.
/// </summary>
public static class Plan
{
    public static readonly IReadOnlyList<WeekInfo> Weeks =
    [
        new("RPE 7", "Settle in. Leave ~3 reps in the tank.", "--w1"),
        new("RPE 8", "Add load from week 1.", "--w2"),
        new("RPE 9", "Hardest week: heavier, extra set.", "--w3"),
        new("RPE 7", "Deload: back off and recover.", "--w4"),
    ];

    public static readonly IReadOnlyList<Session> Sessions =
    [
        new("full", "Full body", "Squat · press · pull", "5–8 minutes, 1–2 rounds.",
        [
            new("90/90 hip switches", "10 per way", "Lie on the floor with both knees bent at 90°, one leg in front and one to the side. Rotate both knees over to the other side. Sit tall."),
            new("Banded lateral walks", "10 per way", "Mini band around your legs, just above the knees or ankles. Quarter squat, step sideways keeping tension on the band. Toes forward, don't let the knees cave in."),
            new("Banded pull-aparts", "×15", "Hold a band at shoulder height with arms straight. Pull it apart until it touches your chest, squeezing your shoulder blades together."),
            new("Scap push-ups", "×15", "In a push-up position with straight arms, let your chest sink between your shoulder blades, then push the floor away to spread them. Arms stay straight."),
        ],
        [
            new("gs", "Goblet squat", "kg", ["3x8", "3x8", "4x6", "3x8"],
                "Hold one dumbbell or kettlebell upright against your chest. Feet a bit wider than hips, toes slightly out. Sit down between your heels, chest up, knees tracking over your toes (don't let them cave in). Go as deep as feels good, then drive up through your whole foot.", 90),
            new("idb", "Incline DB press", "kg", ["3x10", "3x8", "4x8", "3x10"],
                "Bench set to about 30°. Dumbbells at chest level, elbows about 45° from your body (not flared straight out). Press up and slightly in until arms are straight, then lower slowly to the chest. Keep shoulder blades pinned back and feet flat.", 90),
            new("lpd", "Lat pulldown", "kg", ["3x10", "3x10", "4x8", "3x10"],
                "Use the V-handle or parallel grip (palms facing each other). Sit tall with thighs under the pads, lean back slightly. Pull the handle to your upper chest by driving elbows down to your ribs, squeeze your back, then let it rise under control.", 75,
                Note: "Neutral grip."),
            new("su", "Step-ups", "kg", ["3x8", "3x8", "4x8-10", "3x8"],
                "Dumbbell in each hand (or bodyweight to start). Whole foot on the box. Push through the heel of the top leg to stand up tall. Don't push off the bottom foot. Step down slowly. Do all reps on one leg, then switch. Keep the knee in line with your toes.", 75,
                Note: "21-inch box. Reps are per side.", PerSide: true),
            new("hk", "Half-kneeling single-arm DB press", "kg", ["3x8", "3x8", "3x6-8", "3x8"],
                "Kneel on one knee with the other foot forward, like a lunge. Press the dumbbell on the same side as the knee that's down. Squeeze your glute on the kneeling side and brace your core so you don't lean back. Press straight up overhead, lower to shoulder height.", 60,
                Note: "Reps are per side.", PerSide: true),
            new("fp", "Cable face pull", "kg", ["3x12-15", "3x12-15", "3x12-15", "3x12-15"],
                "Rope on the cable set at about eye height. Pull the rope toward your face, splitting the ends apart, elbows high. At the end, rotate your hands back so your fists point up (like a double bicep pose). Pause, then return slowly. Use light weight.", 45,
                Note: "With external rotation."),
            new("cp", "Copenhagen plank", "s", ["3x20", "3x25", "3x30", "2x20"],
                "Lie on your side with your top knee resting on a bench and your forearm on the floor under your shoulder. Lift your hips so your body is in a straight line, held up by the top leg pressing into the bench (inner thigh works). The bottom leg can hang or tuck. Hold, then switch sides.", 30,
                Note: "Short lever: knee on the bench. Time is per side.", PerSide: true),
        ]),
        new("hinge", "Hinge – pull", "RDL · row · thrust", "5–8 minutes, 1–2 rounds.",
        [
            new("Cat / camel", "×10", "On hands and knees. Round your back up toward the ceiling (cat), then let your belly drop and lift your chest (camel). Slow and smooth."),
            new("Side-lying hip abduction", "×12 per side", "Lie on your side, legs straight. Lift the top leg up and slightly back, toes pointing forward. Lower slowly."),
            new("Glute bridges", "×15", "Lie on your back, knees bent, feet flat. Drive through your heels to lift your hips, squeeze your glutes at the top, lower."),
            new("Shoulder wall slides with foam roller", "×12", "Stand facing the wall with your forearms on a foam roller. Roll it up the wall while reaching up, then slide back down."),
        ],
        [
            new("rdl", "DB RDL", "kg", ["3x8", "3x8", "4x6", "3x8"],
                "Dumbbells in front of your thighs, soft knees. Push your hips back as if closing a door with your bum, sliding the dumbbells down your legs with a flat back. Stop when you feel a strong hamstring stretch (around mid-shin), then drive hips forward to stand tall.", 90),
            new("csr", "Chest-supported DB row", "kg", ["3x10", "3x10", "4x8", "3x8"],
                "Lie face down on an incline bench (about 30–45°) with a dumbbell in each hand hanging down. Row the dumbbells up toward your hips, squeezing your shoulder blades together. Lower slowly until arms are straight. Keep your chest on the pad.", 75),
            new("ht", "Hip thrust", "kg", ["3x10", "3x10", "4x8", "3x10"],
                "Upper back against a bench, bar or dumbbell over your hips (use a pad). Feet flat, about hip-width. Tuck your chin, drive through your heels and lift your hips until your body is flat from shoulders to knees. Squeeze your glutes hard at the top, lower under control.", 90),
            new("pu", "Press-ups", "bw", ["3x10", "3x12", "3x12", "3x12"],
                "Hands just wider than shoulders, body in a straight line from head to heels. Lower your chest to just above the floor with elbows about 45° from your body, then push back up. Easier: hands on a bench. Harder (week 3): feet on a bench, slower lowering, or a pause at the bottom.", 60,
                WeekNotes: new Dictionary<int, string> { [2] = "Harder variation this week." }),
            new("cer", "Cable external rotation", "kg", ["3x12", "3x12", "3x12", "3x12"],
                "Cable at elbow height, stand side-on. Hold the handle with the far hand, elbow bent 90° and tucked to your side (a rolled towel under the arm helps). Rotate your forearm out away from your belly, then take 3 full seconds to return. Light weight.", 45,
                Note: "3-second lowering (eccentric)."),
            new("sp", "Side plank", "s", ["3x20", "3x25", "3x30", "2x20"],
                "Lie on your side, forearm under your shoulder, legs stacked (or bottom knee down to make it easier). Lift your hips so you're in a straight line from head to feet. Don't let the hips sag. Hold, then switch sides.", 30,
                Note: "Time is per side.", PerSide: true),
            new("cr", "Calf raises", "kg", ["2x15", "3x12", "3x12", "2x15"],
                "Stand on the edge of a step with your heels hanging off, holding a dumbbell or a rail for balance. Rise up as high as you can on your toes, pause, then lower slowly until you feel a stretch in your calves.", 30,
                Note: "Superset with wrist curls: alternate sets."),
            new("wc", "Wrist curls", "kg", ["2x20", "3x15", "3x15", "2x15-20"],
                "Sit with your forearms resting on your thighs or a bench, palms up, wrists just past the edge, light dumbbell in each hand. Curl the weight up using only your wrists, then lower slowly. Forearms stay still.", 45,
                Note: "Superset with calf raises: alternate sets."),
        ]),
    ];

    public static Session? Find(string? key) => Sessions.FirstOrDefault(s => s.Key == key);

    /// <summary>Parses "3x8-10" into (3, "8-10").</summary>
    public static (int Sets, string Reps) Parse(string target)
    {
        var parts = target.Split('x', 2);
        return (int.TryParse(parts[0], out var s) ? s : 0, parts.Length > 1 ? parts[1] : "");
    }

    /// <summary>Leading number of a rep range, like JavaScript parseInt("12-15") = 12.</summary>
    public static string LeadingNumber(string reps)
    {
        var digits = new string(reps.TakeWhile(char.IsDigit).ToArray());
        return digits;
    }
}
