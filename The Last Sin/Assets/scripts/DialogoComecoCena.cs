using UnityEngine;

public class DialogoComecoCena : MonoBehaviour
{
    public Pausa pausa;


    [Header("Diálogo começo da cena, to cançado")]
   public GameObject painelDialogo;
    
    void Start()
    {
        painelDialogo.SetActive(true);

        pausa.PausarJogo();
    }

 
}
