namespace grade_app;

public static class EctsMarks
{
    static readonly Color LightText = Color.FromArgb("#EEF1F2");
    static readonly Color DarkText = Color.FromArgb("#212121");

    /// <summary>Circle colors for a mark name returned by the server (for example <c>ECTS-FX</c>); a missing or unknown mark gives the gray "undefined" circle.</summary>
    public static (Color Background, Color Text) CircleColors(string? mark) => mark switch
    {
        "ECTS-A" => (Color.FromArgb("#367F27"), LightText),
        "ECTS-B" => (Color.FromArgb("#349920"), LightText),
        "ECTS-C" => (Color.FromArgb("#28AE57"), LightText),
        "ECTS-D" => (Color.FromArgb("#7EBA3C"), LightText),
        "ECTS-E" => (Color.FromArgb("#EDEC51"), DarkText),
        "ECTS-FX" => (Color.FromArgb("#D46141"), LightText),
        "ECTS-F" => (Color.FromArgb("#8A2E15"), LightText),
        _ => (Color.FromArgb("#A0A3A3"), LightText),
    };
}
