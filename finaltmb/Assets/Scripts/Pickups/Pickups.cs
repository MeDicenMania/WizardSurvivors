using UnityEngine;

public class Pickups : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Player")) return;

        ICollectible collectible = GetComponent<ICollectible>();
        if (collectible != null) collectible.Collect();

        Destroy(gameObject);
    }
}