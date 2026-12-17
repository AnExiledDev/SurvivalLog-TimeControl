using System.Text.Json;
using TimeControl.Core;
using Xunit;

namespace TimeControl.Tests;

/// <summary>
/// A hold key does nothing on a key the game binds to one of its own actions, so a default on a game key ships a
/// hold key that never works. Game 1.1.22055 bound X to Transplant Vines and 1.1.22650 bound L to Lock Item, and
/// each was HoldFastKey's default at the time. Camera follow is the other way round: on G it took the key from
/// Plant Patrol, which gives way to any action on its key.
/// </summary>
public class HoldKeyDefaultsTests
{
    [Theory]
    [Trait("Category", "GameBuild")]
    [InlineData(HoldKeys.DefaultFastKey)]
    [InlineData(HoldKeys.DefaultSlowKey)]
    [InlineData(CenterCameraKey.DefaultKey)]
    public void A_default_key_is_no_key_the_game_binds(string key)
    {
        using var input = JsonDocument.Parse(File.ReadAllText(DumpFile("input.json")));
        var taken = input.RootElement.EnumerateObject()
            .Where(action => action.Value.GetProperty("defaultKey").GetString() == key)
            .Select(action => action.Name)
            .ToArray();

        Assert.Empty(taken);
    }

    [Theory]
    [InlineData(HoldKeys.DefaultFastKey)]
    [InlineData(HoldKeys.DefaultSlowKey)]
    public void Camera_follow_starts_on_no_key_the_mod_uses(string modKey)
    {
        Assert.NotEqual(modKey, CenterCameraKey.DefaultKey);
    }

    private static string DumpFile(string name)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var file = Path.Combine(dir.FullName, "game-ref", "BepInEx", "data-dump", name);

            if (File.Exists(file)) return file;
        }

        throw new FileNotFoundException("no game-ref/BepInEx/data-dump above the tests; run tools/refresh-game-ref.sh");
    }
}
