using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicial : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("Nivel1"); // Asegúrate de que el nombre coincide con tu escena
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Salir del juego"); // Solo se ve en el editor
    }

    public void CargarCreditos()
    {
        Debug.Log("Botón Créditos pulsado");
        SceneManager.LoadScene("Credito");
    }

}

