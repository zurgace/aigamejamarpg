using UnityEngine;

namespace Game.Greybox
{
    /// <summary>
    /// Stationary Miyako healer. Rest refill stays on the checkpoint; she only speaks and shows the heal.
    /// </summary>
    public class MiyakoHealer : MonoBehaviour
    {
        static bool _infirmaryVisited;
        static int _restLine;

        public static void Place(Vector3 position, string restId)
        {
            var root = new GameObject("MiyakoHealer_" + restId);
            root.transform.position = position;
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "MiyakoBody";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            var renderer = body.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = new Color(0.749f, 0.890f, 0.812f);
            var staff = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            staff.name = "MiyakoStaff";
            staff.transform.SetParent(root.transform, false);
            staff.transform.localPosition = new Vector3(0.35f, 1.1f, 0.1f);
            staff.transform.localScale = new Vector3(0.08f, 1.1f, 0.08f);
            var staffRenderer = staff.GetComponent<Renderer>();
            if (staffRenderer != null)
                staffRenderer.material.color = new Color(0.847f, 0.839f, 0.800f);
            var healer = root.AddComponent<MiyakoHealer>();
            healer._restId = restId;
            Game.Bosses.MiyakoVisual.UseModel = true;
            Game.Bosses.MiyakoVisual.TryAttach(root);
        }

        string _restId;

        public static void ResetRun()
        {
            _infirmaryVisited = false;
            _restLine = 0;
        }

        public void SpeakRest()
        {
            string line = LineFor(_restId);
            Speak(line, ClipFor(_restId));
            PlayHeal();
            ShowHeal();
        }

        public void SpeakInfirmary()
        {
            string line = _infirmaryVisited
                ? "Back again. Sit."
                : "Your House sends its champion to carry bandages. Wonderful.";
            _infirmaryVisited = true;
            Speak(line, line.StartsWith("Back again") ? "vo_miyako_infirmary_again" : "vo_miyako_infirmary_first");
            PlayHeal();
            ShowHeal();
        }

        public void SpeakAfterDeath()
        {
            Speak("You died. I noticed. Everyone noticed.", "vo_miyako_after_death");
        }

        public static void StopNearby(Vector3 position)
        {
            foreach (var healer in FindObjectsByType<MiyakoHealer>())
            {
                if (healer != null && Vector3.Distance(healer.transform.position, position) > 8f)
                    healer.StopLine();
            }
        }

        void Speak(string line, string clipName)
        {
            StopLine();
            Game.UI.CombatHud.ShowPrompt("Miyako: " + line);
            var clip = Resources.Load<AudioClip>("Audio/" + clipName);
            if (clip == null)
                return;
            var source = GetComponent<AudioSource>();
            if (source == null)
                source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.Play();
        }

        void StopLine()
        {
            var source = GetComponent<AudioSource>();
            if (source != null && source.isPlaying)
                source.Stop();
        }

        static string ClipFor(string restId)
        {
            if (restId == "S1-RC") return "vo_miyako_s1_rest";
            if (restId == "S2-RC") return "vo_miyako_s2_rest";
            if (restId == "S3-RC") return "vo_miyako_s3_rest";
            return "vo_miyako_final_rest";
        }

        public static string LineFor(string restId)
        {
            if (restId == "s1_rest" || restId == "S1-RC")
                return "Already bleeding? Sit down. And stop looking at me like that.";
            if (restId == "s2_rest" || restId == "S2-RC")
                return "Hold still. I've patched up soldiers with more sense.";
            if (restId == "s3_rest" || restId == "S3-RC")
                return "You're still alive. Annoying, but convenient.";
            if (restId == "final_approach" || restId == "FINAL-RC")
                return "Last one. Go and get her, then. Try not to make me do this again.";
            _restLine++;
            return "Hold still.";
        }

        void PlayHeal()
        {
            var bank = Resources.Load<Game.Audio.AudioClipBank>("Audio/AudioClipBank");
            var clip = bank != null ? bank.miyakoHealComplete : null;
            if (clip == null)
                return;
            var source = GetComponent<AudioSource>();
            if (source == null)
                source = gameObject.AddComponent<AudioSource>();
            source.PlayOneShot(clip, 0.8f);
        }

        void ShowHeal()
        {
            var staff = transform.Find("MiyakoStaff");
            if (staff != null)
                staff.localRotation = Quaternion.Euler(0f, 0f, -25f);
            var glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            glow.name = "MiyakoHealGlow";
            glow.transform.SetParent(transform, false);
            glow.transform.localPosition = new Vector3(0f, 1.6f, 0.4f);
            glow.transform.localScale = Vector3.one * 0.45f;
            var renderer = glow.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = new Color(0.498f, 0.878f, 0.690f);
            var collider = glow.GetComponent<Collider>();
            if (collider != null)
                Destroy(collider);
            Destroy(glow, 1.2f);
        }

        void OnTriggerEnter(Collider other)
        {
            if (_restId != "infirmary")
                return;
            if (other.GetComponentInParent<Game.Player.PlayerVitals>() == null)
                return;
            SpeakInfirmary();
        }
    }
}
