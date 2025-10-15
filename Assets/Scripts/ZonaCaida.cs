using UnityEngine;
using UnityEngine.SceneManagement;

public class ZonaCaida : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡Jugador ha caído!");
            SceneManager.LoadScene("Nivel1");
        }
    }
}
