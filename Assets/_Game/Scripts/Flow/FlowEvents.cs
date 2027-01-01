namespace Game.Flow
{
    /// <summary>
    /// Proposed flow events used by the greybox scenes. Capture, ending
    /// and infiltrator-foot events stay unwired until those systems exist.
    /// </summary>
    public static class FlowEvents
    {
        public static event System.Action<string> OnSelectionHover;
        public static event System.Action<string> OnGirlSelected;
        public static event System.Action<bool> OnPauseChanged;
        public static event System.Action<string> OnPrinterOpened;
        public static event System.Action<string> OnPrinterClosed;
        public static event System.Action<string> OnPrinterPurchaseAccepted;
        public static event System.Action<string> OnPrinterPurchaseDenied;
        public static event System.Action<string> OnPrinterStarted;
        public static event System.Action<string> OnPrinterCompleted;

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

        public static void RaisePrinterOpened(string printerId) => OnPrinterOpened?.Invoke(printerId);
        public static void RaisePrinterClosed(string printerId) => OnPrinterClosed?.Invoke(printerId);
        public static void RaisePrinterPurchaseAccepted(string upgradeId) => OnPrinterPurchaseAccepted?.Invoke(upgradeId);
        public static void RaisePrinterPurchaseDenied(string upgradeId) => OnPrinterPurchaseDenied?.Invoke(upgradeId);
        public static void RaisePrinterStarted(string upgradeId) => OnPrinterStarted?.Invoke(upgradeId);
        public static void RaisePrinterCompleted(string upgradeId) => OnPrinterCompleted?.Invoke(upgradeId);
    }
}
