using System;
using UnityEngine;

namespace UcieczkaPrzedSesja.Mechanics
{
    /// <summary>
    /// Rozlana plama kawy (warstwa CoffeePuddle, Is Trigger = true, Sorting Layer Puddles).
    /// Udostępnia API do wykrycia poślizgu przez AI wykładowców w Sprincie 1B.
    /// </summary>
    public class CoffeePuddle : MonoBehaviour
    {
        [SerializeField] private float defaultLifetime = 10f;
        [SerializeField] private float fadeOutDuration = 1.5f;
        [SerializeField] private float minSlipSpeed = 4.5f;
        [SerializeField] private SpriteRenderer visualRenderer;

        [Header("Losowosc wygladu i rozmiaru")]
        [SerializeField] private Sprite[] puddleVariants;
        [SerializeField] private bool randomizeFlipX = true;
        [SerializeField] private bool randomizeFlipY = true;
        [SerializeField, Min(0.1f)] private float minScaleMultiplier = 0.85f;
        [SerializeField, Min(0.1f)] private float maxScaleMultiplier = 1.15f;

        private float remainingLifetime;
        private float initialAlpha = 1f;
        private bool isActive = true;
        private bool variationApplied;
        private Vector3 baseScale = Vector3.one;

        public bool IsActive => isActive;
        public float RemainingLifetime => remainingLifetime;

        public event Action<Collider2D> OnEntityEnteredPuddle;

        private void Awake()
        {
            if (visualRenderer == null)
            {
                visualRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            baseScale = transform.localScale;
            ApplyRandomVariation();

            if (visualRenderer != null)
            {
                initialAlpha = visualRenderer.color.a;
            }

            remainingLifetime = defaultLifetime;
        }

        public void Initialize(float lifetime)
        {
            defaultLifetime = Mathf.Max(1f, lifetime);
            remainingLifetime = defaultLifetime;
            isActive = true;
            ApplyRandomVariation();

            if (visualRenderer != null)
            {
                Color c = visualRenderer.color;
                c.a = initialAlpha;
                visualRenderer.color = c;
            }
        }

        private void ApplyRandomVariation()
        {
            if (variationApplied)
            {
                return;
            }

            variationApplied = true;

            if (visualRenderer != null)
            {
                if (puddleVariants != null && puddleVariants.Length > 0)
                {
                    Sprite selected = puddleVariants[UnityEngine.Random.Range(0, puddleVariants.Length)];
                    if (selected != null)
                    {
                        visualRenderer.sprite = selected;
                    }
                }

                // Odbicia lustrzane bez rotacji, aby zachowac ostry pixel art.
                visualRenderer.flipX = randomizeFlipX && UnityEngine.Random.value > 0.5f;
                bool doFlipY = randomizeFlipY && UnityEngine.Random.value > 0.5f;
                visualRenderer.flipY = doFlipY;

                // Przy Pivot = Bottom (0.5, 0) flipY rysuje sprajt w dol od pivota,
                // wiec odwracamy znak localPosition.y, aby wizual zawsze byl wycentrowany na (0, 0).
                Vector3 visualLocalPos = visualRenderer.transform.localPosition;
                float halfHeightOffset = Mathf.Abs(visualLocalPos.y);
                visualRenderer.transform.localPosition = new Vector3(
                    visualLocalPos.x,
                    doFlipY ? halfHeightOffset : -halfHeightOffset,
                    visualLocalPos.z);
            }

            float minMult = Mathf.Min(minScaleMultiplier, maxScaleMultiplier);
            float maxMult = Mathf.Max(minScaleMultiplier, maxScaleMultiplier);
            float scaleMult = UnityEngine.Random.Range(minMult, maxMult);
            transform.localScale = baseScale * scaleMult;
        }

        private void Update()
        {
            if (!isActive)
            {
                return;
            }

            remainingLifetime -= Time.deltaTime;
            if (remainingLifetime <= fadeOutDuration && visualRenderer != null)
            {
                float ratio = Mathf.Clamp01(remainingLifetime / Mathf.Max(0.01f, fadeOutDuration));
                Color c = visualRenderer.color;
                c.a = initialAlpha * ratio;
                visualRenderer.color = c;
            }

            if (remainingLifetime <= 0f)
            {
                isActive = false;
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Oblicza wektor poślizgu dla wykładowcy wbiegającego w plamę kawy (zachowanie pędu).
        /// </summary>
        public bool TryGetSlipVector(Vector2 incomingVelocity, out Vector2 slipVelocity)
        {
            if (!isActive)
            {
                slipVelocity = Vector2.zero;
                return false;
            }

            Vector2 dir = incomingVelocity.sqrMagnitude > 0.01f ? incomingVelocity.normalized : Vector2.right;
            float speed = Mathf.Max(incomingVelocity.magnitude, minSlipSpeed);
            slipVelocity = dir * speed;
            return true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActive)
            {
                return;
            }

            OnEntityEnteredPuddle?.Invoke(other);
        }
    }
}
