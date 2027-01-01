using UnityEngine;
using UcieczkaPrzedSesja.Data;
using UcieczkaPrzedSesja.Player;

namespace UcieczkaPrzedSesja.Mechanics
{
    /// <summary>
    /// Interaktywny automat z kawą (klawisz E). Posiada ograniczony zapas kubków
    /// i krótki czas parzenia oraz wyświetla prosty wskaźnik na Sorting Layer UI_World.
    /// </summary>
    public class CoffeeVendingMachine : MonoBehaviour
    {
        [SerializeField] private CoffeeGameplayConfig config;
        [SerializeField, Range(2, 3)] private int stockOverride = 3;
        [SerializeField] private bool useStockOverride;
        [SerializeField] private TextMesh promptText;

        private int remainingCoffee;
        private float brewTimer;
        private bool isBrewing;
        private bool playerInRange;
        private CaffeineSystem pendingCustomer;

        public int RemainingCoffee => remainingCoffee;
        public bool IsBrewing => isBrewing;

        private void Awake()
        {
            remainingCoffee = useStockOverride || config == null
                ? stockOverride
                : config.VendingDefaultStock;

            if (promptText == null)
            {
                promptText = GetComponentInChildren<TextMesh>();
            }

            UpdatePromptVisual();
        }

        private void Update()
        {
            if (!isBrewing)
            {
                return;
            }

            brewTimer -= Time.deltaTime;
            if (brewTimer <= 0f)
            {
                CompleteBrew();
            }
        }

        public bool TryInteract(CaffeineSystem customer)
        {
            if (customer == null || isBrewing || remainingCoffee <= 0)
            {
                return false;
            }

            if (customer.CurrentCoffee >= customer.MaxCoffee)
            {
                UpdatePromptVisual("Ekwipunek pelny");
                return false;
            }

            pendingCustomer = customer;
            isBrewing = true;
            brewTimer = config != null ? config.VendingBrewDuration : 1.5f;
            UpdatePromptVisual("Parzenie...");
            return true;
        }

        private void CompleteBrew()
        {
            isBrewing = false;
            brewTimer = 0f;

            if (pendingCustomer != null && remainingCoffee > 0 && pendingCustomer.TryAddCoffee(1))
            {
                remainingCoffee--;
            }

            pendingCustomer = null;
            UpdatePromptVisual();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player == null)
            {
                return;
            }

            playerInRange = true;
            player.SetNearbyVendingMachine(this);
            UpdatePromptVisual();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player == null)
            {
                return;
            }

            playerInRange = false;
            player.ClearNearbyVendingMachine(this);
            UpdatePromptVisual();
        }

        private void UpdatePromptVisual(string customMessage = null)
        {
            if (promptText == null)
            {
                return;
            }

            promptText.gameObject.SetActive(playerInRange || isBrewing);

            if (!string.IsNullOrEmpty(customMessage))
            {
                promptText.text = customMessage;
                return;
            }

            if (isBrewing)
            {
                promptText.text = "Parzenie...";
            }
            else if (remainingCoffee <= 0)
            {
                promptText.text = "Pusto (0)";
            }
            else
            {
                promptText.text = $"[E] Kawa ({remainingCoffee})";
            }
        }
    }
}
