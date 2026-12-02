using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;


public class Interagivel : MonoBehaviour
{
    [Header("Identificação do item")]
    public string idItem;

    [Header("Item Chave?")]
    public bool itemHistoria;

    public GameObject painel;

    private bool coletado = false;

    void OnMouseDown()
    {
        if (Pausa.jogoPausado)
            return;

        if (coletado)
            return;

        if (Inventario.Instance == null)
            return;

        Inventario.Instance.AddItem(idItem);

        coletado = true;

        Destroy(gameObject);

    }
}
