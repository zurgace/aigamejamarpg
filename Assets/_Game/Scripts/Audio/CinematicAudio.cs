using UnityEngine;

namespace Game.Audio
{
    /// <summary>
    /// Plays lounge and ending cues that already have a scene beat.
    /// </summary>
    public class CinematicAudio : MonoBehaviour
    {
        static CinematicAudio _instance;
        AudioClipBank _bank;
        AudioSource _source;
        AudioSource _loop;

        public static CinematicAudio Ensure()
        {
            if (_instance != null)
                return _instance;
            var go = new GameObject("CinematicAudio");
            _instance = go.AddComponent<CinematicAudio>();
            return _instance;
        }

        void Awake()
        {
            _instance = this;
            _bank = Resources.Load<AudioClipBank>("Audio/AudioClipBank");
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
            _loop = gameObject.AddComponent<AudioSource>();
            _loop.playOnAwake = false;
            _loop.loop = true;
            _loop.spatialBlend = 0f;
        }

        public void Play(AudioClip clip, float volume)
        {
            if (clip == null || _source == null)
                return;
            _source.PlayOneShot(clip, volume);
        }

        public void StartLoungeAir()
        {
            if (_bank == null || _bank.loungeAirLoop == null || _loop.isPlaying)
                return;
            _loop.clip = _bank.loungeAirLoop;
            _loop.volume = 0.8f;
            _loop.Play();
        }

        public void StopLoungeAir()
        {
            if (_loop != null && _loop.isPlaying)
                _loop.Stop();
        }

        public AudioClipBank Bank => _bank;
    }
}
