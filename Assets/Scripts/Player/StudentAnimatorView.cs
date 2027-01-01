using UnityEngine;

namespace UcieczkaPrzedSesja.Player
{
    /// <summary>
    /// Warstwa widoku animacji Studenta (standard 5 = 8: N, NE, E, SE, S + flipX dla lewej strony).
    /// Odczytuje stan z PlayerController i steruje Animator oraz SpriteRenderer bez ingerencji w fizykę.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class StudentAnimatorView : MonoBehaviour
    {
        private const float FlipThreshold = -0.05f;
        private const float ThrowFacingDuration = 0.35f;

        private static readonly int DirXHash = Animator.StringToHash("DirX");
        private static readonly int DirYHash = Animator.StringToHash("DirY");
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int ThrowTriggerHash = Animator.StringToHash("Throw");

        [Header("Referencje (buforowane w Awake jeśli puste)")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private float throwFacingTimer;
        private Vector2 lastThrowDirection = Vector2.right;
        private Vector2 lastFacingDirection = Vector2.down;

        /// <summary>Ostatni aktywny kierunek wyświetlany przez animatora (przed odbiciem flipX).</summary>
        public Vector2 CurrentFacingDirection => lastFacingDirection;

        private void Awake()
        {
            if (playerController == null)
            {
                playerController = GetComponentInParent<PlayerController>();
            }

            if (animator == null)
            {
                animator = GetComponent<Animator>();
                if (animator == null)
                {
                    animator = GetComponentInChildren<Animator>();
                }
            }

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer == null)
                {
                    spriteRenderer = GetComponentInChildren<SpriteRenderer>();
                }
            }
        }

        private void OnEnable()
        {
            if (playerController != null)
            {
                playerController.OnThrowCoffee += HandleThrowCoffee;
            }
        }

        private void OnDisable()
        {
            if (playerController != null)
            {
                playerController.OnThrowCoffee -= HandleThrowCoffee;
            }
        }

        private void Update()
        {
            if (playerController == null || animator == null || spriteRenderer == null)
            {
                return;
            }

            if (throwFacingTimer > 0f)
            {
                throwFacingTimer = Mathf.Max(0f, throwFacingTimer - Time.deltaTime);
            }

            bool isMoving = playerController.IsMoving;
            Vector2 desiredDir;

            if (throwFacingTimer > 0f)
            {
                desiredDir = lastThrowDirection;
            }
            else if (isMoving)
            {
                desiredDir = playerController.MoveDirection;
            }
            else
            {
                desiredDir = playerController.AimDirection;
            }

            ApplyFacingAndParams(desiredDir, isMoving);
        }

        private void HandleThrowCoffee(Vector2 throwDirection)
        {
            if (throwDirection.sqrMagnitude > 0.0001f)
            {
                lastThrowDirection = throwDirection.normalized;
            }
            else if (playerController != null && playerController.AimDirection.sqrMagnitude > 0.0001f)
            {
                lastThrowDirection = playerController.AimDirection.normalized;
            }

            throwFacingTimer = ThrowFacingDuration;
            ApplyFacingAndParams(lastThrowDirection, playerController != null && playerController.IsMoving);

            if (animator != null)
            {
                animator.ResetTrigger(ThrowTriggerHash);
                animator.SetTrigger(ThrowTriggerHash);
            }
        }

        private void ApplyFacingAndParams(Vector2 dir, bool isMoving)
        {
            if (dir.sqrMagnitude > 0.0001f)
            {
                lastFacingDirection = dir.normalized;
            }

            // Standard 5 = 8: ujemny X odbijamy poziomo przez flipX, a do Blend Tree zawsze podajemy |dir.x|.
            if (lastFacingDirection.x < FlipThreshold)
            {
                spriteRenderer.flipX = true;
            }
            else if (lastFacingDirection.x > -FlipThreshold)
            {
                spriteRenderer.flipX = false;
            }

            animator.SetFloat(DirXHash, Mathf.Abs(lastFacingDirection.x));
            animator.SetFloat(DirYHash, lastFacingDirection.y);
            animator.SetBool(IsMovingHash, isMoving);
        }
    }
}
