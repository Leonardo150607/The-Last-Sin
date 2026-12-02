using UnityEngine;
using System.Collections;
    public class Pausa : MonoBehaviour
    {
        public GameObject PanelPause;
        public static bool jogoPausado { get; private set; } = false;
        [Header("painel atual")]
        public GameObject painelAtual;
        [Header("proximo painel")]
        public GameObject proximoPainel;


        public void FecharPainel(GameObject painel)
        {
            if (painel != null)
                painel.SetActive(false);

            jogoPausado = false;
            Time.timeScale = 1f;
        }
        public void MudarPainel(GameObject painelAtual, GameObject proximoPainel)
        {
            ProximoDialogo(painelAtual, proximoPainel);
        }

        public void ContinuarJogo(GameObject painel)
        {
            FecharPainel(painel);
        }
        public void OnMouseDown()
        {
            painelAtual.SetActive(true);
            jogoPausado = true;
            Time.timeScale = 0f;
        }

        public void ProximoDialogo(GameObject painelAtual, GameObject proximoPainel)
        {
            painelAtual.SetActive(false);
            proximoPainel.SetActive(true);

            jogoPausado = true;
            Time.timeScale = 0f;
        }


        private void OnDestroy()
        {
            Time.timeScale = 1f;
            jogoPausado = false;
        }

    public void PausarJogo()
    {
        jogoPausado = true;
        Time.timeScale = 0f;
    }



}

