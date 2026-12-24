using ExiledToolkit.Kit;
using TimeControl.Core;
using Xunit;

namespace TimeControl.Tests;

public class TranslationTests
{
    [Fact]
    public void Every_line_is_translated_in_every_language_the_mod_comes_in()
    {
        var problems = TranslationCheck.Problems(typeof(TranslationTests).Assembly, "TimeControl", typeof(KeysTexts), typeof(Texts), typeof(WaitTexts));

        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }
}
