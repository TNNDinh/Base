namespace ColorLockJam
{
    /// <summary>
    /// Booster ids — aligned with BoosterPrice CSV ids and (for Freeze/Unlock) FeatureUnlock ids.
    /// Magnet has no unlock gate (always available, paid).
    /// </summary>
    public enum BoosterType
    {
        Freeze = 5,
        Unlock = 6,
        Magnet = 7,
    }

    /// <summary>Display/availability state of a booster button.</summary>
    public enum BoosterState
    {
        Locked,   // feature not unlocked yet (progression)
        Usable,   // owned (count > 0)
        NeedBuy,  // unlocked but count == 0
    }
}
