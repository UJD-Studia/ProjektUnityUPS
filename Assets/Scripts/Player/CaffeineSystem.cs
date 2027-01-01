using System;
using Unity.Cinemachine;
using UnityEngine;
using UcieczkaPrzedSesja.Data;

namespace UcieczkaPrzedSesja.Player
{
    /// <summary>
    /// Zarządza ekwipunkiem kawy, boostem prędkości, paskiem Stresu,
    /// stanem przedawkowania oraz impulsami kamery Cinemachine.
    /// </summary>
    public class CaffeineSystem : MonoBehaviour
    {
        [SerializeField] private CoffeeGameplayConfig config;
        [SerializeField] private CinemachineImpulseSource impulseSource;

        private int currentCoffee;
        private float currentStress;
        private float boostTimer;
        private float shakeTimer;
        private bool wasOverdosed;

        public CoffeeGameplayConfig Config => config;
        public int CurrentCoffee => currentCoffee;
        public int MaxCoffee => config != null ? config.MaxCoffee : 3;
        public float CurrentStress => currentStress;
        public float MaxStress => config != null ? config.MaxStress : 100f;
        public float StressNormalized => MaxStress > 0f ? Mathf.Clamp01(currentStress / MaxStress) : 0f;
        public float BoostRemainingTime => boostTimer;
        public bool IsBoostActive => boostTimer > 0f;
        public bool IsOverdosed => config != null && currentStress >= config.OverdoseStressThreshold;

        public event Action<int, int> OnCoffeeChanged;
        public event Action<float, float> OnStressChanged;
        public event Action<bool> OnBoostStateChanged;
        public event Action<bool> OnOverdoseStateChanged;

        private void Awake()
        {
            if (impulseSource == null)
            {
                impulseSource = GetComponent<CinemachineImpulseSource>();
            }

            InitializeFromConfig();
        }

        private void Update()
        {
            if (config == null)
            {
                return;
            }

            UpdateBoostTimer(Time.deltaTime);
            UpdateStressDecay(Time.deltaTime);
            UpdateOverdoseShake(Time.deltaTime);
        }

        public void InitializeFromConfig()
        {
            if (config == null)
            {
                return;
            }

            currentCoffee = Mathf.Clamp(config.StartingCoffee, 0, config.MaxCoffee);
            currentStress = 0f;
            boostTimer = 0f;
            shakeTimer = 0f;
            wasOverdosed = false;

            OnCoffeeChanged?.Invoke(currentCoffee, config.MaxCoffee);
            OnStressChanged?.Invoke(currentStress, config.MaxStress);
            OnBoostStateChanged?.Invoke(false);
            OnOverdoseStateChanged?.Invoke(false);
        }

        public bool TryAddCoffee(int amount = 1)
        {
            if (amount <= 0 || config == null || currentCoffee >= config.MaxCoffee)
            {
                return false;
            }

            currentCoffee = Mathf.Min(currentCoffee + amount, config.MaxCoffee);
            OnCoffeeChanged?.Invoke(currentCoffee, config.MaxCoffee);
            return true;
        }

        public bool TryDrinkCoffee()
        {
            if (config == null || currentCoffee <= 0)
            {
                return false;
            }

            currentCoffee--;
            OnCoffeeChanged?.Invoke(currentCoffee, config.MaxCoffee);

            bool wasBoosting = IsBoostActive;
            boostTimer = config.CoffeeBoostDuration;
            if (!wasBoosting)
            {
                OnBoostStateChanged?.Invoke(true);
            }

            currentStress = Mathf.Min(currentStress + config.StressPerCoffee, config.MaxStress);
            OnStressChanged?.Invoke(currentStress, config.MaxStress);

            CheckOverdoseTransition();
            TriggerCameraShake(IsOverdosed ? config.OverdoseShakeForce : config.OverdoseShakeForce * 0.45f);
            return true;
        }

        public bool TryConsumeCoffeeForThrow()
        {
            if (config == null || currentCoffee <= 0)
            {
                return false;
            }

            currentCoffee--;
            OnCoffeeChanged?.Invoke(currentCoffee, config.MaxCoffee);
            return true;
        }

        public int CalculateUnusedCoffeeBonus()
        {
            return config != null ? currentCoffee * config.UnusedCoffeeBonus : 0;
        }

        private void UpdateBoostTimer(float deltaTime)
        {
            if (boostTimer <= 0f)
            {
                return;
            }

            boostTimer = Mathf.Max(0f, boostTimer - deltaTime);
            if (boostTimer <= 0f)
            {
                OnBoostStateChanged?.Invoke(false);
            }
        }

        private void UpdateStressDecay(float deltaTime)
        {
            if (currentStress <= 0f)
            {
                return;
            }

            currentStress = Mathf.Max(0f, currentStress - config.StressDecayPerSecond * deltaTime);
            OnStressChanged?.Invoke(currentStress, config.MaxStress);
            CheckOverdoseTransition();
        }

        private void UpdateOverdoseShake(float deltaTime)
        {
            if (!IsOverdosed)
            {
                shakeTimer = 0f;
                return;
            }

            shakeTimer -= deltaTime;
            if (shakeTimer <= 0f)
            {
                shakeTimer = config.OverdoseShakeInterval;
                TriggerCameraShake(config.OverdoseShakeForce);
            }
        }

        private void CheckOverdoseTransition()
        {
            bool overdosedNow = IsOverdosed;
            if (overdosedNow != wasOverdosed)
            {
                wasOverdosed = overdosedNow;
                OnOverdoseStateChanged?.Invoke(overdosedNow);
            }
        }

        private void TriggerCameraShake(float force)
        {
            if (impulseSource == null || force <= 0f)
            {
                return;
            }

            Vector2 randomDir = UnityEngine.Random.insideUnitCircle.normalized;
            impulseSource.GenerateImpulse(new Vector3(randomDir.x, randomDir.y, 0f) * force);
        }
    }
}
