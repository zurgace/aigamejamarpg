namespace Game.Flow
{
    /// <summary>
    /// Sector 4 stays off until the Lantern Ward route is ready.
    /// </summary>
    public static class Sector4Route
    {
        public const bool Ready = false;

        public static string AfterSector3()
        {
            var run = RunState.Instance;
            if (Ready && run != null && run.Sector4Enabled)
                return GameFlow.Sector4Scene;
            return GameFlow.FinalScene;
        }
    }
}
