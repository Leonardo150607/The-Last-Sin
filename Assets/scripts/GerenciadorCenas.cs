
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public class GerenciadorCenas : MonoBehaviour
{
    public List<string> cenas = new List<string>();

    public bool possuiChave = false;

    public int finalPiorAinda = 0;

    public static GerenciadorCenas Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void TrocarCena(int numeroCena)
    {
        if (numeroCena >= 0 && numeroCena < cenas.Count)
        {
            Debug.Log("Indo para: " + cenas[numeroCena]);

            SceneManager.LoadScene(cenas[numeroCena]);
        }
        else
        {
            Debug.LogError("Número de cena inválido: " + numeroCena);
        }
    }
}
