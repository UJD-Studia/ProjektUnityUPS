using UnityEngine;

public class Ruch2D : MonoBehaviour
{
    public float predkosc = 5f;
    private Rigidbody2D rb;
    private Vector2 kierunekRuchu;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Sprawdza strzałki lewo/prawo (A/D) oraz góra/dół (W/S)
        float ruchX = Input.GetAxisRaw("Horizontal"); 
        float ruchY = Input.GetAxisRaw("Vertical");
        
        // Łączy kierunki i normalizuje je (żeby postać nie poruszała się szybciej chodząc na ukos)
        kierunekRuchu = new Vector2(ruchX, ruchY).normalized;
    }

    void FixedUpdate()
    {
        // Ustawia prędkość gracza na osi X oraz Y jednocześnie
        rb.linearVelocity = kierunekRuchu * predkosc;
    }
}