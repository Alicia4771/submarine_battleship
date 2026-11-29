public static class ColorMemorySessionFlow
{
    public enum MainColorEntryMode
    {
        PracticeThenMain = 0,
        ReadyToStartMain = 1
    }


    private static MainColorEntryMode nextEntryMode =
        MainColorEntryMode.PracticeThenMain;


    private static bool hasPendingEntryMode =
        false;


    public static void SetNextEntryMode(
        MainColorEntryMode mode
    )
    {
        nextEntryMode =
            mode;

        hasPendingEntryMode =
            true;
    }


    public static bool TryConsumeNextEntryMode(
        out MainColorEntryMode mode
    )
    {
        if (!hasPendingEntryMode)
        {
            mode =
                MainColorEntryMode.PracticeThenMain;

            return false;
        }


        mode =
            nextEntryMode;

        hasPendingEntryMode =
            false;

        return true;
    }


    public static void Reset()
    {
        nextEntryMode =
            MainColorEntryMode.PracticeThenMain;

        hasPendingEntryMode =
            false;
    }
}
