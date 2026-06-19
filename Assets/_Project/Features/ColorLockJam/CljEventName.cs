/// <summary>
/// Color Lock Jam event names (TigerForge). Emit/listen via EventManager with these constants.
/// </summary>
public static partial class EventName
{
    // Currency & life
    public const string CljCoinChanged = "CljCoinChanged";
    public const string CljLifeChanged = "CljLifeChanged";

    // Gameplay
    public const string CljKeyMatched = "CljKeyMatched";
    public const string CljLockOpened = "CljLockOpened";
    public const string CljBoardChanged = "CljBoardChanged";
    public const string CljLevelWin = "CljLevelWin";
    public const string CljLevelLose = "CljLevelLose";

    // Meta
    public const string CljFeatureUnlocked = "CljFeatureUnlocked";
    public const string CljBoosterChanged = "CljBoosterChanged";
}
