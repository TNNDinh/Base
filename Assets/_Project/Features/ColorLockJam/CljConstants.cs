namespace ColorLockJam
{
    /// <summary>
    /// Global economy / gameplay constants for Color Lock Jam.
    /// Per-level balance lives in LevelConfig CSV; these are app-wide economy rules.
    /// </summary>
    public static class CljConstants
    {
        public const int MAX_LIFE = 5;
        public const long START_COIN = 1000;
        public const int START_LIFE = 5;
        public const long LIFE_REGEN_SECONDS = 15 * 60; // 1 life / 15 minutes
        public const long COIN_PER_LEVEL = 40;
        public const long PAY_TO_CONTINUE_COIN = 900;
        public const int PAY_TO_CONTINUE_EXTRA_SECONDS = 20;

        // Boosters
        public const int FREEZE_DURATION_SECONDS = 30;
    }
}
