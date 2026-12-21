using System.Collections.Generic;
using UnityEngine;

public class ShopScript : MonoBehaviour
{

    [SerializeField] private Material outlineMaterial;
    private SpriteRenderer spriteRenderer;
    private Material originalMaterial;

    [SerializeField] private bool highlightShop;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalMaterial = spriteRenderer.sharedMaterial;
    }
    public void SetOutline(bool active)
    {
        spriteRenderer.material = active ? outlineMaterial : originalMaterial;
    }
    // Update is called once per frame
    void Update()
    {


        if (highlightShop && GameManager.instance.currentState == GameManager.GameState.Gameplay)
        {
            ShopEnter();
        }

    }

    void ShopEnter()
    {
        if (Input.GetKeyUp(KeyCode.E))
        {
            GameManager.instance.StartShoping();
           
        }
    }

  

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("entro");
            highlightShop = true;
            SetOutline(true);

        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("entront");
            highlightShop = false;
            SetOutline(false);

        }
    }
}
