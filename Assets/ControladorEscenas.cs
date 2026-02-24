using UnityEngine;
using UnityEngine.SceneManagement; // ¡Esto es obligatorio!

public class ControladorEscenas : MonoBehaviour
{
    // Deben decir "public void" para que el botón las encuentre
    public void IrAlJuego()
    {
        SceneManager.LoadScene("SampleScene"); // Usa el nombre exacto que veo en tu carpeta
    }

    public void IrAlMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void IrAVictoria()
    {
        SceneManager.LoadScene("victoria"); // Ojo con las mayúsculas
    }
}