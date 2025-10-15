using UnityEngine;

public class Esfera : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            FindAnyObjectByType<GameManager>().SumaPuntos();
            Destroy(gameObject);
        }
    }

}
