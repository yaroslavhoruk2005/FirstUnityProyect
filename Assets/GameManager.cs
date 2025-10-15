using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public TMP_Text textoNumeroPuntos;
    private int puntos;

    private List<GameObject> cubos = new List<GameObject>();

    void Start()
    {
        puntos = 0;
        textoNumeroPuntos.text = "0";

        GameObject[] todosLosCubos = GameObject.FindGameObjectsWithTag("Puntos");
        cubos.AddRange(todosLosCubos);
    }

    public void SumaPuntos()
    {
        puntos++;
        textoNumeroPuntos.text = puntos.ToString();
    }

    public void CuboDestruido(GameObject cubo)
    {
        cubos.Remove(cubo);

        if (cubos.Count == 0)
        {
            string escenaActual = SceneManager.GetActiveScene().name;

            if (escenaActual == "Nivel1")
            {
                SceneManager.LoadScene("Nivel2"); 
            }
            else if (escenaActual == "Nivel2")
            {
                SceneManager.LoadScene("EscenaVictoria");
            }
        }
    }
}
