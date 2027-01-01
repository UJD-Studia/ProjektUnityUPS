using UnityEngine;
using UcieczkaPrzedSesja.Data;
using UcieczkaPrzedSesja.Player;

namespace UcieczkaPrzedSesja.Mechanics
{
    /// <summary>
    /// Mebel na warstwie Furniture_Pushable. Normalnie bardzo ciężki i zablokowany,
    /// natomiast podczas aktywnego boostu kofeinowego podatny na taranowanie i przesuwanie.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PushableFurniture : MonoBehaviour
    {
        [SerializeField] private CoffeeGameplayConfig config;
        [SerializeField] private float linearDamping = 6f;

        private Rigidbody2D rb;
        private bool isUnlockedForPush;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.linearDamping = linearDamping;
            LockFurniture();
        }

        private void FixedUpdate()
        {
            // Po ustaniu ruchu mebla na booście automatycznie blokujemy go ponownie.
            if (isUnlockedForPush && rb.linearVelocity.sqrMagnitude < 0.01f)
            {
                LockFurniture();
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            CaffeineSystem caffeine = collision.gameObject.GetComponent<CaffeineSystem>();
            if (caffeine == null || !caffeine.IsBoostActive)
            {
                return;
            }

            UnlockForPush();

            Vector2 pushDir = ((Vector2)transform.position - (Vector2)collision.transform.position).normalized;
            float pushSpeed = config != null ? config.BoostPushSpeed : 5.5f;
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, pushDir * pushSpeed, 12f * Time.fixedDeltaTime);
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            CaffeineSystem caffeine = collision.gameObject.GetComponent<CaffeineSystem>();
            if (caffeine != null && isUnlockedForPush && rb.linearVelocity.sqrMagnitude < 0.05f)
            {
                LockFurniture();
            }
        }

        private void UnlockForPush()
        {
            if (isUnlockedForPush)
            {
                return;
            }

            isUnlockedForPush = true;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.mass = config != null ? config.PushableBoostMass : 2.5f;
        }

        private void LockFurniture()
        {
            isUnlockedForPush = false;
            rb.linearVelocity = Vector2.zero;
            rb.mass = config != null ? config.PushableNormalMass : 1000f;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
    }
}
