internal static class AppState
{
    public static string PlayerName { get; set; } = "Player";
    public static int Speed { get; set; } = 6;
    public static bool SoundEnabled { get; set; } = true;
    public static System.Collections.Generic.List<int> Scores { get; } = new();
}
