using UnityEngine;

public class EnemigoBoss : MonoBehaviour
{
    [Header("Estadísticas")]
    public int vidaMax = 100;
    private int vidaActual;

    [Header("Movimiento")]
    public float velocidadMovimiento = 15f; // Qué tan rápido sube y baja
    public float distanciaRecorrido = 3f;  // Qué tanto espacio recorre hacia arriba y abajo
    private Vector3 posicionInicial;

    void Start()
    {
        vidaActual = vidaMax;

        // Guardamos la posición exacta donde pusiste a la araña en el escenario
        // para que la onda suba y baje tomando este punto como el centro.
        posicionInicial = transform.position;
    }

    void Update()
    {
        // 1. Calculamos la nueva posición en Y usando la onda de Tiempo x Velocidad
        float nuevoY = posicionInicial.y + Mathf.Sin(Time.time * velocidadMovimiento) * distanciaRecorrido;

        // 2. Le aplicamos esa nueva altura a la araña, manteniendo su X (y su Z) original
        transform.position = new Vector3(transform.position.x, nuevoY, transform.position.z);
    }

    // Detección del golpe del misil
    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Enemy"))
        {
            RecibirDano(20);
            // Destruimos el misil para que no la atraviese de largo
            Destroy(otro.gameObject);
        }
    }

    public void RecibirDano(int cantidad)
    {
        vidaActual -= cantidad;
        Debug.Log("¡Impacto! Vida de la Araña: " + vidaActual);

        if (vidaActual <= 0)
        {
            Debug.Log("¡Jefe destruido!");
            Destroy(gameObject);
        }
    }
}