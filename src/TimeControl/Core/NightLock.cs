namespace TimeControl.Core;

/// <summary>
/// The Relaxed Night: from the start of the night until the character goes to sleep, the game holds normal speed and
/// refuses every speed change but pause and normal speed (GameTimeManager.ChangeGameSpeed returns early). A speed the
/// mod asks for in that time becomes normal speed, so a resume still resumes.
/// </summary>
public static class NightLock
{
    public static int Allowed(int level, bool isLocked) =>
        isLocked && level is PauseToggle.Double or PauseToggle.Triple or PauseToggle.Slow ? PauseToggle.Normal : level;
}
