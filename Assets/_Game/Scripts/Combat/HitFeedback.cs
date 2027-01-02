using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// One confirmed hit and the feedback it earns.
    /// </summary>
    public struct HitFeedbackCue
    {
        public GameObject Attacker;
        public GameObject Victim;
        public bool VictimIsPlayer;
        public bool Heavy;
        /// <summary>A projectile, beam, turret or other hit delivered from a distance.</summary>
        public bool Remote;
        /// <summary>Seconds the attacker holds still. 0 means no hit lag.</summary>
        public float HitLagSeconds;
        public bool BodyFlash;
        public bool ScreenFlash;
    }

    /// <summary>
    /// Hit package for confirmed hits: attacker hit lag, bass rumble, white body flash
    /// and the player's bright screen flash. Targets call this only after they accept
    /// damage, so misses, dodges, parries, guards and blocked hits never reach it.
    /// Presentation only. Damage and death rules stay in each target.
    /// </summary>
    public static class HitFeedback
    {
        // A little above the GDD's global hit-stop values. Only the attacker stops here,
        // so the extra weight does not stall the rest of a squad fight.
        public const float LightLag = 0.05f;
        public const float SpecialLag = 0.07f;
        public const float HeavyLag = 0.10f;
        public const float PlayerHurtLag = 0.05f;
        public const float PlayerHeavyHurtLag = 0.08f;
        /// <summary>Damage from which a hit on the player counts as heavy.</summary>
        public const float PlayerHeavyHurtDamage = 14f;
        public const float BodyFlashSeconds = 0.08f;
        public const float HeavyBodyFlashSeconds = 0.10f;

        /// <summary>Raised once per confirmed hit, in Play Mode and in EditMode tests.</summary>
        public static event System.Action<HitFeedbackCue> OnHit;

        /// <summary>Counts confirmed hits so a caller can tell whether its attack landed.</summary>
        public static int LandedCount { get; private set; }

        public static bool ScreenFlashEnabled
        {
            get => PlayerPrefs.GetInt("settings.hitFlash", 1) == 1;
            set
            {
                PlayerPrefs.SetInt("settings.hitFlash", value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLoad()
        {
            OnHit = null;
            LandedCount = 0;
        }

        /// <summary>Real time that stops while the pause menu is open.</summary>
        public static float DeltaTime => Game.Flow.PauseMenu.IsPaused ? 0f : Time.unscaledDeltaTime;

        public static float LagFor(AttackCategory category)
        {
            switch (category)
            {
                case AttackCategory.Heavy:
                case AttackCategory.Plunge:
                    return HeavyLag;
                case AttackCategory.ReversedTide:
                case AttackCategory.Signature:
                    return SpecialLag;
                default:
                    return LightLag;
            }
        }

        /// <summary>Delivers an attack and reports whether the target accepted it.</summary>
        public static bool Deliver(ICombatTarget target, in AttackInfo attack)
        {
            int before = LandedCount;
            target.ReceiveAttack(attack);
            return LandedCount != before;
        }

        /// <param name="flashBody">False for bosses and for a body that is showing a telegraph.</param>
        public static void EnemyHit(in AttackInfo attack, GameObject victim, float damage, bool flashBody)
        {
            if (damage <= 0f || victim == null)
                return;
            float lag = LagFor(attack.Category);
            Play(new HitFeedbackCue
            {
                Attacker = attack.Attacker,
                Victim = victim,
                Heavy = lag > LightLag,
                Remote = attack.Remote || attack.Attacker == victim,
                HitLagSeconds = CanLag(attack, victim) ? lag : 0f,
                BodyFlash = flashBody
            });
        }

        public static void PlayerHit(in AttackInfo attack, GameObject victim, float damage)
        {
            // The hero's own plunge can overlap the hero. That is not an enemy hit.
            if (damage <= 0f || victim == null || attack.Attacker == victim)
                return;
            bool heavy = damage >= PlayerHeavyHurtDamage;
            Play(new HitFeedbackCue
            {
                Attacker = attack.Attacker,
                Victim = victim,
                VictimIsPlayer = true,
                Heavy = heavy,
                Remote = attack.Remote,
                HitLagSeconds = CanLag(attack, victim) ? (heavy ? PlayerHeavyHurtLag : PlayerHurtLag) : 0f,
                BodyFlash = true,
                ScreenFlash = true
            });
        }

        static bool CanLag(in AttackInfo attack, GameObject victim)
        {
            if (attack.Remote || attack.Attacker == null || attack.Attacker == victim)
                return false;
            // Only fighters hold still. Hazards and spent projectiles have no motion to stop.
            return attack.Attacker.GetComponent<ICombatTarget>() != null;
        }

        static void Play(in HitFeedbackCue cue)
        {
            LandedCount++;
            if (Application.isPlaying)
            {
                if (cue.HitLagSeconds > 0f)
                    HitLag.Begin(cue.Attacker, cue.HitLagSeconds);
                if (cue.BodyFlash)
                    HitFlash.Begin(cue.Victim, cue.Heavy ? HeavyBodyFlashSeconds : BodyFlashSeconds);
                if (cue.ScreenFlash && ScreenFlashEnabled)
                    PlayerHitScreenFlash.Begin(cue.Heavy);
            }
            OnHit?.Invoke(cue);
        }
    }
}
