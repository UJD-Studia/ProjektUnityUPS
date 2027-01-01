using UnityEngine;
using UcieczkaPrzedSesja.Data;

namespace UcieczkaPrzedSesja.Mechanics
{
    /// <summary>
    /// Rzucony kubek kawy lecący w stronę kursora. Po trafieniu w przeszkodę
    /// lub osiągnięciu maksymalnego zasięgu rozbija się i tworzy plamę CoffeePuddle.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class CoffeeProjectile : MonoBehaviour
    {
        [SerializeField] private float fallbackSpeed = 11f;
        [SerializeField] private float fallbackMaxRange = 5.5f;
        [SerializeField] private float fallbackPuddleLifetime = 10f;
        [SerializeField] private string obstaclesLayerName = "Obstacles";

        private Rigidbody2D rb;
        private Vector2 startPosition;
        private Vector2 travelDirection = Vector2.right;
        private float speed;
        private float maxRange;
        private float puddleLifetime;
        private GameObject puddlePrefab;
        private int obstaclesLayer;
        private bool isInitialized;
        private bool hasShattered;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            obstaclesLayer = LayerMask.NameToLayer(obstaclesLayerName);
        }

        public void Initialize(
            Vector2 direction,
            CoffeeGameplayConfig config,
            GameObject spawnedPuddlePrefab,
            float targetDistanceOverride = -1f)
        {
            travelDirection = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            speed = config != null ? config.ProjectileSpeed : fallbackSpeed;
            float configMaxRange = config != null ? config.ProjectileMaxRange : fallbackMaxRange;
            maxRange = targetDistanceOverride >= 0f
                ? Mathf.Clamp(targetDistanceOverride, 0.5f, configMaxRange)
                : configMaxRange;
            puddleLifetime = config != null ? config.PuddleLifetime : fallbackPuddleLifetime;
            puddlePrefab = spawnedPuddlePrefab;

            startPosition = rb.position;
            isInitialized = true;
            rb.linearVelocity = travelDirection * speed;
        }

        private void FixedUpdate()
        {
            if (!isInitialized || hasShattered)
            {
                return;
            }

            if (Vector2.Distance(startPosition, rb.position) >= maxRange)
            {
                Vector2 landingPoint = startPosition + travelDirection * maxRange;
                rb.position = landingPoint;
                transform.position = landingPoint;
                Shatter();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasShattered || other.isTrigger)
            {
                return;
            }

            if (other.gameObject.layer == obstaclesLayer)
            {
                Shatter();
            }
        }

        private void Shatter()
        {
            if (hasShattered)
            {
                return;
            }

            hasShattered = true;
            rb.linearVelocity = Vector2.zero;

            if (puddlePrefab != null)
            {
                GameObject puddleObj = Instantiate(puddlePrefab, transform.position, Quaternion.identity);
                CoffeePuddle puddle = puddleObj.GetComponent<CoffeePuddle>();
                if (puddle != null)
                {
                    puddle.Initialize(puddleLifetime);
                }
            }

            Destroy(gameObject);
        }
    }
}
