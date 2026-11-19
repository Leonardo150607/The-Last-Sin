using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;


public class Interagível : MonoBehaviour
{
    [Header("Identificação do item")]
    public string idItem;

    private bool coletado = false;

    void OnMouseDown()
    {
        if (Pausa.jogoPausado)
            return;

        if (coletado)
            return;

        if (Inventário.Instance == null)
            return;

        Inventário.Instance.AddItem(idItem);

        coletado = true;

        Destroy(gameObject);

        Debug.Log("Item coletado: " + idItem);
    }
}
