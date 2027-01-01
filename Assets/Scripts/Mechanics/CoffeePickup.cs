using UnityEngine;
using UcieczkaPrzedSesja.Player;

namespace UcieczkaPrzedSesja.Mechanics
{
    /// <summary>
    /// Luźny kubek kawy do automatycznego zebrania przez trigger.
    /// Znika wyłącznie wtedy, gdy Student ma miejsce w ekwipunku (currentCoffee &lt; maxCoffee).
    /// </summary>
    public class CoffeePickup : MonoBehaviour
    {
        [SerializeField, Min(1)] private int coffeeAmount = 1;

        private void OnTriggerEnter2D(Collider2D other)
        {
            CaffeineSystem caffeineSystem = other.GetComponent<CaffeineSystem>();
            if (caffeineSystem == null)
            {
                return;
            }

            if (caffeineSystem.TryAddCoffee(coffeeAmount))
            {
                Destroy(gameObject);
            }
        }
    }
}
