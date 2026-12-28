using TimeControl.Core;
using Xunit;

namespace TimeControl.Tests;

public class MenuFreezeTests
{
    private static FreezeSnapshot Frozen(bool menu = false, bool held = false, float elapsed = 0.1f) => new(true, menu, held, elapsed);

    [Fact]
    public void A_freeze_with_a_player_menu_open_is_lifted_so_the_speed_keys_work()
    {
        var step = MenuFreeze.Next(MenuFreeze.Start, Frozen(menu: true));

        Assert.True(step.Lifts);
    }

    [Fact]
    public void A_freeze_made_as_the_menu_opens_is_lifted_once_the_menu_shows()
    {
        var first = MenuFreeze.Next(MenuFreeze.Start, Frozen());
        var shown = MenuFreeze.Next(first.State, Frozen(menu: true));

        Assert.False(first.Lifts);
        Assert.True(shown.Lifts);
    }

    [Fact]
    public void A_freeze_no_player_menu_followed_belongs_to_the_game_and_stays()
    {
        var state = MenuFreeze.Start;

        for (var i = 0; i < 12; i++) state = MenuFreeze.Next(state, Frozen()).State;

        var menuLater = MenuFreeze.Next(state, Frozen(menu: true));

        Assert.False(menuLater.Lifts);
    }

    [Fact]
    public void A_screen_the_game_holds_time_for_keeps_its_freeze_even_over_a_menu()
    {
        var step = MenuFreeze.Next(MenuFreeze.Start, Frozen(menu: true, held: true));

        Assert.False(step.Lifts);
    }

    [Fact]
    public void Once_the_game_ends_its_own_freeze_the_next_menu_freeze_is_lifted_again()
    {
        var state = MenuFreeze.Start;

        for (var i = 0; i < 12; i++) state = MenuFreeze.Next(state, Frozen()).State;

        state = MenuFreeze.Next(state, new FreezeSnapshot(false, false, false, 0.1f)).State;

        Assert.True(MenuFreeze.Next(state, Frozen(menu: true)).Lifts);
    }

    [Fact]
    public void Nothing_is_lifted_when_the_world_is_not_frozen()
    {
        var step = MenuFreeze.Next(MenuFreeze.Start, new FreezeSnapshot(false, true, false, 0.1f));

        Assert.False(step.Lifts);
    }

    private static readonly FreezeHolds Nothing = new(false, false, 0, false, false, false);

    /// <summary>Checks a tenth of a second apart, as the clock check runs, for the given real seconds.</summary>
    private static (MenuFreeze State, int Reports) FrozenFor(float seconds)
    {
        var state = MenuFreeze.Start;
        var reports = 0;

        for (var at = 0f; at < seconds; at += 0.1f)
        {
            var step = MenuFreeze.Next(state, Frozen());

            state = step.State;
            if (step.Reports) reports++;
        }

        return (state, reports);
    }

    [Fact]
    public void The_pause_key_lifts_a_freeze_of_the_games_that_nothing_holds_once_it_has_lasted()
    {
        var (state, _) = FrozenFor(MenuFreeze.StuckSeconds + 1f);

        Assert.True(MenuFreeze.CanLiftOnKey(state, Nothing));
    }

    [Fact]
    public void The_pause_key_leaves_a_short_freeze_alone()
    {
        var (state, _) = FrozenFor(MenuFreeze.StuckSeconds - 2f);

        Assert.IsType<MenuFreeze.Games>(state);
        Assert.False(MenuFreeze.CanLiftOnKey(state, Nothing));
    }

    [Fact]
    public void The_pause_key_never_lifts_a_freeze_a_player_menu_made_or_no_freeze()
    {
        var justFrozen = MenuFreeze.Next(MenuFreeze.Start, Frozen()).State;

        Assert.False(MenuFreeze.CanLiftOnKey(justFrozen, Nothing));
        Assert.False(MenuFreeze.CanLiftOnKey(MenuFreeze.Start, Nothing));
    }

    [Theory]
    [InlineData("player menu")]
    [InlineData("held screen")]
    [InlineData("menu hold")]
    [InlineData("game waiting")]
    [InlineData("map jump")]
    [InlineData("input off")]
    public void The_pause_key_leaves_a_long_freeze_alone_while_something_holds_it(string reason)
    {
        var holds = reason switch
        {
            "player menu" => Nothing with { IsPlayerMenuOpen = true },
            "held screen" => Nothing with { IsHeldScreenOpen = true },
            "menu hold" => Nothing with { MenuHolds = 1 },
            "game waiting" => Nothing with { IsGameWaiting = true },
            "map jump" => Nothing with { IsMapJump = true },
            _ => Nothing with { IsInputOff = true },
        };
        var (state, _) = FrozenFor(MenuFreeze.StuckSeconds * 5);

        Assert.False(MenuFreeze.CanLiftOnKey(state, holds), reason);
    }

    [Fact]
    public void A_long_freeze_of_the_games_is_reported_once()
    {
        var (_, reports) = FrozenFor(MenuFreeze.ReportSeconds * 3);

        Assert.Equal(1, reports);
    }

    [Fact]
    public void A_freeze_shorter_than_the_report_time_is_not_reported()
    {
        var (_, reports) = FrozenFor(MenuFreeze.ReportSeconds - 1f);

        Assert.Equal(0, reports);
    }

    [Fact]
    public void A_new_freeze_counts_its_age_from_zero_after_the_last_one_ends()
    {
        var (state, _) = FrozenFor(MenuFreeze.StuckSeconds + 1f);

        state = MenuFreeze.Next(state, new FreezeSnapshot(false, false, false, 0.1f)).State;
        state = MenuFreeze.Next(state, Frozen()).State;

        Assert.False(MenuFreeze.CanLiftOnKey(state, Nothing));
    }
}
