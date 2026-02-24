using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para reiniciar o cambiar de escena

public class IAEnemigo : MonoBehaviour {
    public float velocidad = 4f;
    public float distancia = 20f;
    private float posXInicial;

    void Start() { 
        posXInicial = transform.position.x; 
    }

    void Update() {
        // Movimiento de patrulla (Requisito de IA simple)
        float nuevaX = posXInicial + Mathf.Sin(Time.time * velocidad) * distancia;
        transform.position = new Vector2(nuevaX, transform.position.y);
    }

    // Detectar colisión con el jugador
    void OnCollisionEnter2D(Collision2D col) {
        if (col.gameObject.CompareTag("Player")) {
            Debug.Log("¡HAS PERDIDO!");
            // Opción A: Reiniciar el nivel actual
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
            
            // Opción B: Si tienes una escena de derrota llamada "Derrota"
            // SceneManager.LoadScene("Derrota");
        }
    }
}