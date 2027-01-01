namespace Game.Flow
{
    /// <summary>
    /// Proposed flow events used by the greybox scenes. Capture, printer, ending
    /// and infiltrator-foot events stay unwired until those systems exist.
    /// </summary>
    public static class FlowEvents
    {
        public static event System.Action<string> OnSelectionHover;
        public static event System.Action<string> OnGirlSelected;
        public static event System.Action<bool> OnPauseChanged;

        public static void RaiseSelectionHover(string girlId)
        {
            OnSelectionHover?.Invoke(girlId);
        }

        public static void RaiseGirlSelected(string girlId)
        {
            OnGirlSelected?.Invoke(girlId);
        }

        public static void RaisePauseChanged(bool paused)
        {
            OnPauseChanged?.Invoke(paused);
        }
    }
}
