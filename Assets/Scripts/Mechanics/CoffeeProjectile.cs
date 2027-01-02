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

        [Header("Odsuniecie plamy od sciany (wzdłuż normalnej)")]
        [SerializeField] private float horizontalWallClearance = 0.62f;
        [SerializeField] private float verticalWallClearance = 0.45f;

        private Rigidbody2D rb;
        private CircleCollider2D circleCollider;
        private Vector2 startPosition;
        private Vector2 travelDirection = Vector2.right;
        private float speed;
        private float maxRange;
        private float puddleLifetime;
        private float castRadius = 0.14f;
        private GameObject puddlePrefab;
        private int obstaclesLayer;
        private ContactFilter2D obstacleFilter;
        private readonly RaycastHit2D[] castHits = new RaycastHit2D[4];
        private bool isInitialized;
        private bool hasShattered;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            circleCollider = GetComponent<CircleCollider2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            obstaclesLayer = LayerMask.NameToLayer(obstaclesLayerName);

            if (circleCollider != null)
            {
                castRadius = Mathf.Max(0.05f, circleCollider.radius);
            }

            obstacleFilter = new ContactFilter2D
            {
                useTriggers = false,
                useLayerMask = true,
                layerMask = obstaclesLayer >= 0 ? (1 << obstaclesLayer) : 0
            };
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

            // Synchronizujemy startPosition i rb.position z transform.position (przy Physics2D.autoSyncTransforms = false).
            Vector2 origin = transform.position;
            startPosition = origin;
            rb.position = origin;
            isInitialized = true;
            rb.linearVelocity = travelDirection * speed;
        }

        private void FixedUpdate()
        {
            if (!isInitialized || hasShattered)
            {
                return;
            }

            Vector2 currentPos = rb.position;
            float traveled = Vector2.Distance(startPosition, currentPos);
            float remaining = Mathf.Max(0f, maxRange - traveled);
            float stepDist = Mathf.Min(speed * Time.fixedDeltaTime, remaining);

            // Ciągły CircleCast zapobiega przebijaniu cienkich ścian i daje dokładny punkt oraz normalną trafienia.
            if (stepDist > 0.0001f && obstaclesLayer >= 0)
            {
                Vector2 castOrigin = currentPos + (circleCollider != null ? circleCollider.offset : Vector2.zero);
                int hitCount = Physics2D.CircleCast(castOrigin, castRadius, travelDirection, obstacleFilter, castHits, stepDist);
                if (hitCount > 0)
                {
                    RaycastHit2D hit = castHits[0];
                    Vector2 hitNormal = hit.normal.sqrMagnitude > 0.0001f ? hit.normal.normalized : -travelDirection;
                    Vector2 spawnPos = ComputeWallPuddlePosition(hit.point, hitNormal);
                    Shatter(spawnPos, hit.point, hitNormal, hit.collider != null ? hit.collider.name : "Obstacle");
                    return;
                }
            }

            if (traveled >= maxRange)
            {
                Vector2 landingPoint = startPosition + travelDirection * maxRange;
                rb.position = landingPoint;
                transform.position = landingPoint;
                Shatter(landingPoint);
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
                Vector2 currentPos = rb.position;
                Vector2 closest = other.ClosestPoint(currentPos);
                Vector2 toProjectile = currentPos - closest;
                Vector2 hitNormal = toProjectile.sqrMagnitude > 0.0001f ? toProjectile.normalized : -travelDirection;
                Vector2 spawnPos = ComputeWallPuddlePosition(closest, hitNormal);
                Shatter(spawnPos, closest, hitNormal, other.name);
            }
        }

        /// <summary>
        /// Odsuwa środek plamy od trafionej ściany w głąb podłogi wzdłuż normalnej,
        /// dopasowując dystans do półosi plamy (X dla ścian bocznych, Y dla poziomych).
        /// </summary>
        private Vector2 ComputeWallPuddlePosition(Vector2 hitPoint, Vector2 hitNormal)
        {
            Vector2 offset = new Vector2(
                hitNormal.x * horizontalWallClearance,
                hitNormal.y * verticalWallClearance);
            return hitPoint + offset;
        }

        private void Shatter(Vector2 puddlePosition, Vector2? hitPoint = null, Vector2? hitNormal = null, string hitName = null)
        {
            if (hasShattered)
            {
                return;
            }

            hasShattered = true;
            rb.linearVelocity = Vector2.zero;
            rb.position = puddlePosition;
            transform.position = puddlePosition;

            if (hitPoint.HasValue && hitNormal.HasValue)
            {
                Debug.Log($"[CoffeeProjectile] Hit {hitName} at {hitPoint.Value:F2} (normal={hitNormal.Value:F2}) -> puddle spawn={puddlePosition:F2}");
            }

            if (puddlePrefab != null)
            {
                GameObject puddleObj = Instantiate(puddlePrefab, puddlePosition, Quaternion.identity);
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
