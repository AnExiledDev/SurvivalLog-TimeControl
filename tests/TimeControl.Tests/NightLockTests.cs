using TimeControl.Core;
using Xunit;

namespace TimeControl.Tests;

/// <summary>
/// On a Relaxed Night the game allows only pause and normal speed, and refuses any faster or slower level. A resume
/// the mod asks for at the old speed would be refused and leave the game paused, so it resumes at normal speed.
/// </summary>
public class NightLockTests
{
    [Theory]
    [InlineData(PauseToggle.Double)]
    [InlineData(PauseToggle.Triple)]
    [InlineData(PauseToggle.Slow)]
    public void On_a_relaxed_night_a_resume_at_another_speed_resumes_at_normal_speed(int lastRunningLevel)
    {
        var resume = PauseToggle.Target(isPaused: true, lastRunningLevel);

        Assert.Equal(PauseToggle.Normal, NightLock.Allowed(resume, isLocked: true));
    }

    [Theory]
    [InlineData(PauseToggle.Paused)]
    [InlineData(PauseToggle.Normal)]
    public void On_a_relaxed_night_pause_and_normal_speed_go_through(int level)
    {
        Assert.Equal(level, NightLock.Allowed(level, isLocked: true));
    }

    [Theory]
    [InlineData(PauseToggle.Paused)]
    [InlineData(PauseToggle.Normal)]
    [InlineData(PauseToggle.Double)]
    [InlineData(PauseToggle.Triple)]
    [InlineData(PauseToggle.Slow)]
    public void On_any_other_night_every_speed_goes_through(int level)
    {
        Assert.Equal(level, NightLock.Allowed(level, isLocked: false));
    }
}
