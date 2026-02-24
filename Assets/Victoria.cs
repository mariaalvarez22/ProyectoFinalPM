using UnityEngine;
using UnityEngine.SceneManagement;

public class Victoria : MonoBehaviour 
{
    // IMPORTANTE: Debe llamarse exactamente así y ser 2D
    void OnTriggerEnter2D(Collider2D otro) 
    {
        if (otro.CompareTag("Player")) 
        {
            SceneManager.LoadScene("Victoria"); 
        }
    }
}