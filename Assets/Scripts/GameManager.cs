using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text textoNumeroPuntos;
    private int puntos;
    private int totalEsfera;

    void Start()
    {
        puntos = 0;
        textoNumeroPuntos.text = "0";
        totalEsfera = transform.childCount;
    }

    public void SumaPuntos()
    {
        puntos++;
        textoNumeroPuntos.text = puntos.ToString();

        if (puntos >= 5)
        {
            Debug.Log("¡Nivel completado por puntuación!");
            PasarDeNivel();
        }
    }



    void PasarDeNivel()
    {
        string escenaActual = SceneManager.GetActiveScene().name;

        if (escenaActual == "Nivel1")
        {
            SceneManager.LoadScene("Nivel2");
        }
        else if (escenaActual == "Nivel2")
        {
            SceneManager.LoadScene("Victoria");
        }
        else
        {
            Debug.Log("¡Juego completado o siguiente nivel no definido!");
        }
    }

}




