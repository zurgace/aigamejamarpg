using Game.Flow;
using UnityEngine;

namespace Game.Audio
{
    /// <summary>
    /// Plays set 6 selection and pause clips. Other set 6 events stay unwired.
    /// </summary>
    public class FlowAudio : MonoBehaviour
    {
        AudioClipBank _bank;
        AudioSource _source;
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
        }

        void OnEnable()
        {
            FlowEvents.OnSelectionHover += HandleHover;
            FlowEvents.OnGirlSelected += HandleSelected;
            FlowEvents.OnPauseChanged += HandlePause;
        }

        void OnDisable()
        {
            FlowEvents.OnSelectionHover -= HandleHover;
            FlowEvents.OnGirlSelected -= HandleSelected;
            FlowEvents.OnPauseChanged -= HandlePause;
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

        void Play(AudioClip clip)
        {
            if (clip == null || _source == null)
                return;
            _source.PlayOneShot(clip);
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
