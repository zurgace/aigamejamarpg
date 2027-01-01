using Game.Flow;
using UnityEngine;

namespace Game.Audio
{
    /// <summary>
    /// Plays set 6 selection, pause, and printer clips. Capture, ending, and footstep events stay unwired.
    /// </summary>
    public class FlowAudio : MonoBehaviour
    {
        AudioClipBank _bank;
        AudioSource _source;
        AudioSource _printSource;
        float _lastHoverTime = -1f;

        public static void Ensure()
        {
            if (FindAnyObjectByType<FlowAudio>() != null)
                return;
            var go = new GameObject("FlowAudio");
            DontDestroyOnLoad(go);
            go.AddComponent<FlowAudio>();
        }

        void Awake()
        {
            _bank = Resources.Load<AudioClipBank>("Audio/AudioClipBank");
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
            _source.ignoreListenerPause = true;
            _printSource = gameObject.AddComponent<AudioSource>();
            _printSource.playOnAwake = false;
            _printSource.spatialBlend = 0f;
            _printSource.ignoreListenerPause = true;
        }

        void OnEnable()
        {
            FlowEvents.OnSelectionHover += HandleHover;
            FlowEvents.OnGirlSelected += HandleSelected;
            FlowEvents.OnPauseChanged += HandlePause;
            FlowEvents.OnPrinterOpened += HandlePrinterOpened;
            FlowEvents.OnPrinterClosed += HandlePrinterClosed;
            FlowEvents.OnPrinterPurchaseAccepted += HandlePrinterAccepted;
            FlowEvents.OnPrinterPurchaseDenied += HandlePrinterDenied;
            FlowEvents.OnPrinterStarted += HandlePrinterStarted;
            FlowEvents.OnPrinterCompleted += HandlePrinterCompleted;
        }

        void OnDisable()
        {
            FlowEvents.OnSelectionHover -= HandleHover;
            FlowEvents.OnGirlSelected -= HandleSelected;
            FlowEvents.OnPauseChanged -= HandlePause;
            FlowEvents.OnPrinterOpened -= HandlePrinterOpened;
            FlowEvents.OnPrinterClosed -= HandlePrinterClosed;
            FlowEvents.OnPrinterPurchaseAccepted -= HandlePrinterAccepted;
            FlowEvents.OnPrinterPurchaseDenied -= HandlePrinterDenied;
            FlowEvents.OnPrinterStarted -= HandlePrinterStarted;
            FlowEvents.OnPrinterCompleted -= HandlePrinterCompleted;
        }

        void HandleHover(string girlId)
        {
            if (Time.unscaledTime - _lastHoverTime < 0.05f)
                return;
            _lastHoverTime = Time.unscaledTime;
            int index = HoverIndex(girlId);
            if (_bank == null || _bank.selectHover == null || index < 0 || index >= _bank.selectHover.Length)
                return;
            Play(_bank.selectHover[index]);
        }

        void HandleSelected(string girlId)
        {
            Play(_bank != null ? _bank.selectConfirm : null);
        }

        void HandlePause(bool paused)
        {
            if (_bank == null)
                return;
            Play(paused ? _bank.pauseIn : _bank.pauseOut);
        }

        void HandlePrinterOpened(string printerId) => Play(_bank != null ? _bank.printerUiOpen : null);
        void HandlePrinterClosed(string printerId) => Play(_bank != null ? _bank.printerUiClose : null);
        void HandlePrinterAccepted(string upgradeId) => Play(_bank != null ? _bank.printerPurchase : null);
        void HandlePrinterDenied(string upgradeId) => Play(_bank != null ? _bank.uiError : null);

        void HandlePrinterStarted(string upgradeId)
        {
            if (_bank == null || _printSource == null)
                return;
            if (_bank.printerIntake != null)
                Play(_bank.printerIntake, 0.8f);
            if (_bank.printerPrint == null)
                return;
            _printSource.clip = _bank.printerPrint;
            _printSource.volume = 0.7f;
            _printSource.Play();
        }

        void HandlePrinterCompleted(string upgradeId)
        {
            if (_printSource != null && _printSource.isPlaying)
                _printSource.Stop();
            Play(_bank != null ? _bank.printerComplete : null);
        }

        void Play(AudioClip clip)
        {
            Play(clip, 1f);
        }

        void Play(AudioClip clip, float volume)
        {
            if (clip == null || _source == null)
                return;
            _source.PlayOneShot(clip, volume);
        }

        static int HoverIndex(string girlId)
        {
            if (string.IsNullOrEmpty(girlId) || girlId.Length < 2 || girlId[0] != 'G')
                return -1;
            if (!int.TryParse(girlId.Substring(1), out int order))
                return -1;
            return order - 1;
        }
    }
}
