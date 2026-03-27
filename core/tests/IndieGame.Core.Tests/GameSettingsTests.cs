using IndieGame.Core;

namespace IndieGame.Core.Tests;

public class GameSettingsTests
{
    [Fact]
    public void Defaults_AreSet()
    {
        var settings = new GameSettings();

        Assert.Equal("Indie Game", settings.Title);
        Assert.Equal(60, settings.TargetFps);
    }
}
