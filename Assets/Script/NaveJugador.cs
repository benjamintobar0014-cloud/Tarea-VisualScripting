using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class NaveJugador : MonoBehaviour
{
    public float velocidad = 10f;
    public GameObject misilPrefab;
    public Transform puntoDisparo;

    private Rigidbody2D rb;
    private Vector2 movimiento;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // S�per importante: gravedad en 0 para que el F-18 no se caiga como piedra
        rb.gravityScale = 0f;
        // Congelamos la rotaci�n para que no empiece a dar vueltas si choca con algo
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        // 1. Recogemos el Input en Update (se ejecuta cada frame de la pantalla)
        float movX = Input.GetAxisRaw("Horizontal");
        float movY = Input.GetAxisRaw("Vertical");
        movimiento = new Vector2(movX, movY).normalized;

        // Disparo con clic derecho (1)
        if (Input.GetMouseButtonDown(1))
        {
            Disparar();
        }
    }

    void FixedUpdate()
    {
        // 2. Aplicamos el movimiento en FixedUpdate (se ejecuta sincronizado con el motor de f�sicas)
        rb.linearVelocity = movimiento * velocidad;
    }

    void Disparar()
    {
        Instantiate(misilPrefab, puntoDisparo.position, puntoDisparo.rotation);
    }
}