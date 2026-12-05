public static class GameRunState
{
    private static bool initialized;
    private static bool crimsonAvailable;
    private static bool azureAvailable;
    private static bool goldAvailable;

    public static bool DoubleJumpLost { get; private set; }
    public static int RestorationCount { get; private set; }
    public static int PlatformLossCount { get; private set; }
    public static Pigment SelectedPigment { get; private set; }
    public static bool HasWon { get; private set; }

    public static void EnsureStarted()
    {
        if (!initialized) ResetRun();
    }

    public static void ResetRun()
    {
        initialized = true;
        DoubleJumpLost = false;
        RestorationCount = 0;
        PlatformLossCount = 0;
        HasWon = false;
        crimsonAvailable = true;
        azureAvailable = true;
        goldAvailable = true;
        SelectedPigment = Pigment.Crimson;
    }

    public static bool IsPigmentAvailable(Pigment pigment)
    {
        EnsureStarted();
        switch (pigment)
        {
            case Pigment.Crimson: return crimsonAvailable;
            case Pigment.Azure: return azureAvailable;
            case Pigment.Gold: return goldAvailable;
            default: return false;
        }
    }

    public static void SelectPigment(Pigment pigment)
    {
        if (IsPigmentAvailable(pigment)) SelectedPigment = pigment;
    }

    public static bool TryLosePigment(Pigment pigment)
    {
        if (!IsPigmentAvailable(pigment)) return false;
        switch (pigment)
        {
            case Pigment.Crimson: crimsonAvailable = false; break;
            case Pigment.Azure: azureAvailable = false; break;
            case Pigment.Gold: goldAvailable = false; break;
            default: return false;
        }

        if (SelectedPigment == pigment)
        {
            if (crimsonAvailable) SelectedPigment = Pigment.Crimson;
            else if (azureAvailable) SelectedPigment = Pigment.Azure;
            else if (goldAvailable) SelectedPigment = Pigment.Gold;
        }
        return true;
    }

    public static bool TryLoseDoubleJump()
    {
        EnsureStarted();
        if (DoubleJumpLost) return false;
        DoubleJumpLost = true;
        return true;
    }

    public static bool TryLosePlatform()
    {
        EnsureStarted();
        PlatformLossCount++;
        return true;
    }

    public static void RecordRestoration()
    {
        EnsureStarted();
        RestorationCount++;
    }

    public static void MarkWon()
    {
        EnsureStarted();
        HasWon = true;
    }
}
