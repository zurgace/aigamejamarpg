namespace Game.Flow
{
    /// <summary>
    /// Sector 4 stays off until the Lantern Ward route is ready.
    /// </summary>
    public static class Sector4Route
    {
        public const bool Ready = true;

        public static string AfterSector3()
        {
            return GameFlow.FinalScene;
        }
    }
}
