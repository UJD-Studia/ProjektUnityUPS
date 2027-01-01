using UnityEngine;

namespace UcieczkaPrzedSesja.Data
{
    /// <summary>
    /// Konfiguracja balansu ruchu Studenta, gospodarki kofeinowej, rzutu kubkiem,
    /// paska Stresu i automatów z kawą.
    /// </summary>
    [CreateAssetMenu(
        fileName = "DefaultCoffeeConfig",
        menuName = "Ucieczka przed Sesja/Coffee Gameplay Config")]
    public class CoffeeGameplayConfig : ScriptableObject
    {
        [Header("Ruch Studenta")]
        [Tooltip("Bazowa prędkość poruszania się Studenta (jednostki/s).")]
        [SerializeField, Min(0.5f)] private float baseMoveSpeed = 4.2f;

        [Tooltip("Mnożnik prędkości podczas aktywnego boostu kofeinowego.")]
        [SerializeField, Min(1f)] private float coffeeSpeedMultiplier = 1.55f;

        [Tooltip("Czas trwania boostu prędkości po wypiciu jednej kawy (s).")]
        [SerializeField, Min(0.5f)] private float coffeeBoostDuration = 3.5f;

        [Tooltip("Normalna responsywność zmiany kierunku ruchu.")]
        [SerializeField, Min(1f)] private float normalTurnAcceleration = 25f;

        [Header("Gospodarka Kofeinowa")]
        [Tooltip("Liczba kubków kawy na starcie piętra.")]
        [SerializeField, Min(0)] private int startingCoffee = 1;

        [Tooltip("Maksymalna liczba kubków kawy w ekwipunku Studenta.")]
        [SerializeField, Min(1)] private int maxCoffee = 3;

        [Tooltip("Bonus punktowy za każdy niewykorzystany kubek na koniec piętra.")]
        [SerializeField, Min(0)] private int unusedCoffeeBonus = 50;

        [Header("Rzut kubkiem i plama kawy")]
        [Tooltip("Prędkość lotu rzuconego kubka (jednostki/s).")]
        [SerializeField, Min(1f)] private float projectileSpeed = 11f;

        [Tooltip("Maksymalny zasięg lotu kubka przed rozbiciem (jednostki).")]
        [SerializeField, Min(0.5f)] private float projectileMaxRange = 5.5f;

        [Tooltip("Czas utrzymywania się rozlanej plamy kawy na podłodze (s).")]
        [SerializeField, Min(1f)] private float puddleLifetime = 10f;

        [Header("Stres i przedawkowanie")]
        [Tooltip("Maksymalna wartość paska Stresu.")]
        [SerializeField, Min(1f)] private float maxStress = 100f;

        [Tooltip("Przyrost Stresu po wypiciu jednego kubka kawy.")]
        [SerializeField, Min(0f)] private float stressPerCoffee = 35f;

        [Tooltip("Tempo samoistnego spadku Stresu na sekundę.")]
        [SerializeField, Min(0f)] private float stressDecayPerSecond = 8f;

        [Tooltip("Próg Stresu (0..maxStress), od którego zaczyna się efekt przedawkowania.")]
        [SerializeField, Range(0f, 100f)] private float overdoseStressThreshold = 75f;

        [Tooltip("Siła bezwładności skrętu przy przedawkowaniu (mniejsza wartość = większy poślizg na zakrętach).")]
        [SerializeField, Min(0.5f)] private float overdoseTurnDrag = 4.5f;

        [Tooltip("Siła impulsu drżenia kamery (Cinemachine Impulse) przy przedawkowaniu.")]
        [SerializeField, Min(0f)] private float overdoseShakeForce = 0.35f;

        [Tooltip("Odstęp między impulsami drżenia kamery w stanie przedawkowania (s).")]
        [SerializeField, Min(0.1f)] private float overdoseShakeInterval = 0.35f;

        [Header("Taranowanie mebli")]
        [Tooltip("Prędkość impulsowa przekazywana meblowi podczas taranowania na booście.")]
        [SerializeField, Min(0.5f)] private float boostPushSpeed = 5.5f;

        [Tooltip("Masa mebla w stanie spoczynku (poza boostem Studenta).")]
        [SerializeField, Min(10f)] private float pushableNormalMass = 1000f;

        [Tooltip("Masa mebla podczas taranowania na booście.")]
        [SerializeField, Min(0.5f)] private float pushableBoostMass = 2.5f;

        [Header("Automat z kawą")]
        [Tooltip("Czas parzenia i wydania jednego kubka z automatu (s).")]
        [SerializeField, Min(0.2f)] private float vendingBrewDuration = 1.5f;

        [Tooltip("Domyślna liczba kubków dostępnych w automacie (2–3).")]
        [SerializeField, Range(2, 3)] private int vendingDefaultStock = 3;

        public float BaseMoveSpeed => baseMoveSpeed;
        public float CoffeeSpeedMultiplier => coffeeSpeedMultiplier;
        public float CoffeeBoostDuration => coffeeBoostDuration;
        public float NormalTurnAcceleration => normalTurnAcceleration;
        public int StartingCoffee => startingCoffee;
        public int MaxCoffee => maxCoffee;
        public int UnusedCoffeeBonus => unusedCoffeeBonus;
        public float ProjectileSpeed => projectileSpeed;
        public float ProjectileMaxRange => projectileMaxRange;
        public float PuddleLifetime => puddleLifetime;
        public float MaxStress => maxStress;
        public float StressPerCoffee => stressPerCoffee;
        public float StressDecayPerSecond => stressDecayPerSecond;
        public float OverdoseStressThreshold => overdoseStressThreshold;
        public float OverdoseTurnDrag => overdoseTurnDrag;
        public float OverdoseShakeForce => overdoseShakeForce;
        public float OverdoseShakeInterval => overdoseShakeInterval;
        public float BoostPushSpeed => boostPushSpeed;
        public float PushableNormalMass => pushableNormalMass;
        public float PushableBoostMass => pushableBoostMass;
        public float VendingBrewDuration => vendingBrewDuration;
        public int VendingDefaultStock => vendingDefaultStock;
    }
}
