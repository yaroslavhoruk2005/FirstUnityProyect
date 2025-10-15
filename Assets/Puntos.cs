using UnityEngine;

public class Puntos : MonoBehaviour
{
    public GameManager gameManager;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            gameManager.SumaPuntos();
            gameManager.CuboDestruido(gameObject); // avisamos al GameManager
            Destroy(gameObject);
        }
    }
}
