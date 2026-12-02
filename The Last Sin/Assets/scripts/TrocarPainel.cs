using UnityEngine;

public class BotaoTrocarPainel : MonoBehaviour
{
    public GameObject painelAtual;
    public GameObject proximoPainel;

    public void Trocar()
    {
        Pausa pausa = FindAnyObjectByType<Pausa>();

        if (pausa == null)
            return;

        pausa.MudarPainel(painelAtual, proximoPainel);
    }
}
