namespace IndieGame.Core;

public sealed class GameSettings
{
    public string Title { get; init; } = "Indie Game";
    public int TargetFps { get; init; } = 60;
}
