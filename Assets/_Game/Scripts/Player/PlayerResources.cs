using Game.Data;
using Game.Flow;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Mana for special moves and stamina for parkour. Numbers come from ResourceTuning.
    /// </summary>
    public class PlayerResources : MonoBehaviour
    {
        public static bool WallRunTrial { get; set; }
        public static bool InJumpQuest { get; set; }

        public static void ClearTraversalFlags()
        {
            WallRunTrial = false;
            InJumpQuest = false;
        }

        ResourceTuning _tuning;
        float _mana;
        float _stamina;
        float _regenDelay;
        float _groundedFullFor;
        float _manaFlash;
        bool _requiredMove;

        public float Mana => _mana;
        public float Stamina => _stamina;
        public float MaxMana
        {
            get
            {
                float max = Tuning().MaxMana(Level());
                var run = RunState.Instance;
                if (run != null && run.PrinterTier >= 1)
                    max += 10f;
                return max;
            }
        }
        public float MaxStamina => Tuning().staminaMax;
        public bool ManaFlashing => _manaFlash > 0f;
        public ResourceTuning Tuning()
        {
            if (_tuning == null)
                _tuning = ResourceTuning.Load();
            return _tuning;
        }

        void Awake()
        {
            RefillAll();
            var run = RunState.Instance;
            if (run != null && run.HasStoredResources)
            {
                _mana = Mathf.Clamp(run.StoredMana, 0f, MaxMana);
                _stamina = Mathf.Clamp(run.StoredStamina, 0f, MaxStamina);
            }
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (_manaFlash > 0f)
                _manaFlash -= dt;
            var motor = GetComponent<ThirdPersonPlayerController>();
            bool grounded = motor != null && motor.IsGrounded && !motor.IsWallRunning;
            if (!grounded)
            {
                _regenDelay = Tuning().staminaRegenDelay;
                _groundedFullFor = 0f;
                return;
            }
            if (_regenDelay > 0f)
            {
                _regenDelay -= dt;
                return;
            }
            if (_stamina < MaxStamina)
                _stamina = Mathf.Min(MaxStamina, _stamina + Tuning().staminaRegenPerSecond * dt);
            else
                _groundedFullFor += dt;
            Store();
        }

        public float StaminaAlpha(bool grounded)
        {
            if (!grounded || _stamina < MaxStamina - 0.01f || _groundedFullFor < Tuning().staminaFadeDelay)
                return 1f;
            return Tuning().staminaFadeAlpha;
        }

        public bool TrySpendMana(float cost)
        {
            if (cost <= 0f)
                return true;
            if (_mana + 0.001f < cost)
            {
                _manaFlash = 0.35f;
                return false;
            }
            _mana -= cost;
            Store();
            return true;
        }

        public void RefundMana(float amount)
        {
            if (amount <= 0f)
                return;
            _mana = Mathf.Min(MaxMana, _mana + amount);
            Store();
        }

        public void GainMana(float amount)
        {
            RefundMana(amount);
        }

        public void MarkRequiredMove()
        {
            _requiredMove = true;
        }

        public bool TrySpendStamina(float cost)
        {
            if (cost <= 0f)
                return true;
            if (_stamina + 0.001f >= cost)
            {
                _stamina -= cost;
                _regenDelay = Tuning().staminaRegenDelay;
                Store();
                return true;
            }
            if (_requiredMove || InJumpQuest)
            {
                _stamina = 0f;
                _requiredMove = false;
                Store();
                return true;
            }
            return false;
        }

        public void DrainStamina(float amount)
        {
            if (amount <= 0f)
                return;
            if (_stamina <= 0f && (_requiredMove || InJumpQuest))
                return;
            _stamina = Mathf.Max(0f, _stamina - amount);
            _regenDelay = Tuning().staminaRegenDelay;
            Store();
        }

        public void RefillStamina()
        {
            _stamina = MaxStamina;
            Store();
        }

        public void RefillAll()
        {
            _mana = MaxMana;
            _stamina = MaxStamina;
            Store();
        }

        public void AddLevelMana()
        {
            _mana = Mathf.Min(MaxMana, _mana + Tuning().manaPerLevel);
            Store();
        }

        void Store()
        {
            RunState.Instance?.StoreResources(_mana, _stamina);
        }

        static int Level()
        {
            var run = RunState.Instance;
            return run != null && run.InRun ? Mathf.Max(1, run.Level) : 1;
        }
    }
}
