using UnityEngine;

public class Gavetas : MonoBehaviour
{
    public Sprite spriteFechado;
    public Sprite spriteAberto;

    public GameObject itemDentro;

    private SpriteRenderer spriteRenderer;

    private bool aberta = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        itemDentro.SetActive(false);
    }
    void OnMouseDown()
    {
        if (Pausa.jogoPausado)
            return;

        if (aberta)
            return;

        aberta = true;

        spriteRenderer.sprite = spriteAberto;

        itemDentro.SetActive(true);
    }
}