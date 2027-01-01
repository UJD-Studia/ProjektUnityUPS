using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UcieczkaPrzedSesja.Data;
using UcieczkaPrzedSesja.Mechanics;

namespace UcieczkaPrzedSesja.Player
{
    /// <summary>
    /// Obsługuje ruch 8-kierunkowy Studenta, niezależne celowanie 360° w stronę kursora,
    /// boost kofeinowy, bezwładność przy przedawkowaniu oraz akcje kawowe (New Input System).
    /// Wystawia czyste właściwości i zdarzenia gotowe pod Animator PixelLab (5 = 8).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CaffeineSystem))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Konfiguracja i wejście")]
        [SerializeField] private CoffeeGameplayConfig config;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string actionMapName = "Player";

        [Header("Rzucanie i wizualizacja celowania")]
        [SerializeField] private GameObject coffeeProjectilePrefab;
        [SerializeField] private GameObject coffeePuddlePrefab;
        [SerializeField] private Transform throwOrigin;
        [SerializeField] private Transform aimIndicator;
        [SerializeField] private float aimIndicatorRadius = 0.55f;

        private Rigidbody2D rb;
        private CaffeineSystem caffeineSystem;
        private Camera mainCamera;

        private InputAction moveAction;
        private InputAction aimAction;
        private InputAction throwAction;
        private InputAction drinkAction;
        private InputAction interactAction;

        private Vector2 rawMoveInput;
        private Vector2 aimScreenPosition;
        private Vector2 aimWorldPosition;
        private CoffeeVendingMachine nearbyVendingMachine;

        public Vector2 MoveDirection { get; private set; }
        public Vector2 AimDirection { get; private set; } = Vector2.right;
        public bool IsMoving { get; private set; }

        public event Action<Vector2> OnThrowCoffee;
        public event Action OnDrinkCoffee;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            caffeineSystem = GetComponent<CaffeineSystem>();
            mainCamera = Camera.main;

            // Gwarancja standardów fizyki 2D Top-Down zgodnie z regułami projektu.
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            if (config == null && caffeineSystem != null)
            {
                config = caffeineSystem.Config;
            }

            BindInputActions();
        }

        private void OnEnable()
        {
            EnableInputActions();
        }

        private void OnDisable()
        {
            DisableInputActions();
        }

        private void Update()
        {
            ReadMoveAndAimInputs();
            UpdateAimIndicator();
        }

        private void FixedUpdate()
        {
            ApplyMovement();
        }

        public void SetNearbyVendingMachine(CoffeeVendingMachine machine)
        {
            nearbyVendingMachine = machine;
        }

        public void ClearNearbyVendingMachine(CoffeeVendingMachine machine)
        {
            if (nearbyVendingMachine == machine)
            {
                nearbyVendingMachine = null;
            }
        }

        private void BindInputActions()
        {
            if (inputActions == null)
            {
                return;
            }

            InputActionMap map = inputActions.FindActionMap(actionMapName, false);
            if (map == null)
            {
                return;
            }

            moveAction = map.FindAction("Move", false);
            aimAction = map.FindAction("Aim", false);
            throwAction = map.FindAction("ThrowCoffee", false);
            drinkAction = map.FindAction("DrinkCoffee", false);
            interactAction = map.FindAction("Interact", false);
        }

        private void EnableInputActions()
        {
            moveAction?.Enable();
            aimAction?.Enable();

            if (throwAction != null)
            {
                throwAction.performed += HandleThrowPerformed;
                throwAction.Enable();
            }

            if (drinkAction != null)
            {
                drinkAction.performed += HandleDrinkPerformed;
                drinkAction.Enable();
            }

            if (interactAction != null)
            {
                interactAction.performed += HandleInteractPerformed;
                interactAction.Enable();
            }
        }

        private void DisableInputActions()
        {
            moveAction?.Disable();
            aimAction?.Disable();

            if (throwAction != null)
            {
                throwAction.performed -= HandleThrowPerformed;
                throwAction.Disable();
            }

            if (drinkAction != null)
            {
                drinkAction.performed -= HandleDrinkPerformed;
                drinkAction.Disable();
            }

            if (interactAction != null)
            {
                interactAction.performed -= HandleInteractPerformed;
                interactAction.Disable();
            }
        }

        private void ReadMoveAndAimInputs()
        {
            if (moveAction != null)
            {
                rawMoveInput = moveAction.ReadValue<Vector2>();
                MoveDirection = rawMoveInput.sqrMagnitude > 1f ? rawMoveInput.normalized : rawMoveInput;
                IsMoving = MoveDirection.sqrMagnitude > 0.01f;
            }

            if (aimAction != null && mainCamera != null)
            {
                aimScreenPosition = aimAction.ReadValue<Vector2>();
                Vector3 worldMouse = mainCamera.ScreenToWorldPoint(
                    new Vector3(aimScreenPosition.x, aimScreenPosition.y, -mainCamera.transform.position.z));
                aimWorldPosition = worldMouse;
                Vector2 delta = aimWorldPosition - rb.position;
                if (delta.sqrMagnitude > 0.0001f)
                {
                    AimDirection = delta.normalized;
                }
            }
        }

        private void UpdateAimIndicator()
        {
            if (aimIndicator == null)
            {
                return;
            }

            aimIndicator.localPosition = (Vector3)(AimDirection * aimIndicatorRadius) + new Vector3(0f, 0.25f, 0f);
            float angle = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;
            aimIndicator.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void ApplyMovement()
        {
            if (config == null)
            {
                return;
            }

            float speed = config.BaseMoveSpeed;
            if (caffeineSystem.IsBoostActive)
            {
                speed *= config.CoffeeSpeedMultiplier;
            }

            Vector2 targetVelocity = MoveDirection * speed;
            // Przy przedawkowaniu kofeiny skręty dostają wyraźnej bezwładności.
            float response = caffeineSystem.IsOverdosed ? config.OverdoseTurnDrag : config.NormalTurnAcceleration;
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, response * Time.fixedDeltaTime);
        }

        private void HandleThrowPerformed(InputAction.CallbackContext context)
        {
            if (config == null || coffeeProjectilePrefab == null)
            {
                return;
            }

            if (!caffeineSystem.TryConsumeCoffeeForThrow())
            {
                return;
            }

            Vector3 spawnPos = throwOrigin != null ? throwOrigin.position : transform.position + new Vector3(0f, 0.25f, 0f);
            float cursorDistance = Vector2.Distance(spawnPos, aimWorldPosition);
            float clampedDistance = Mathf.Clamp(cursorDistance, 0.5f, config.ProjectileMaxRange);

            GameObject projectileObj = Instantiate(coffeeProjectilePrefab, spawnPos, Quaternion.identity);
            CoffeeProjectile projectile = projectileObj.GetComponent<CoffeeProjectile>();
            if (projectile != null)
            {
                projectile.Initialize(AimDirection, config, coffeePuddlePrefab, clampedDistance);
            }

            OnThrowCoffee?.Invoke(AimDirection);
        }

        private void HandleDrinkPerformed(InputAction.CallbackContext context)
        {
            if (caffeineSystem.TryDrinkCoffee())
            {
                OnDrinkCoffee?.Invoke();
            }
        }

        private void HandleInteractPerformed(InputAction.CallbackContext context)
        {
            if (nearbyVendingMachine != null)
            {
                nearbyVendingMachine.TryInteract(caffeineSystem);
            }
        }
    }
}
