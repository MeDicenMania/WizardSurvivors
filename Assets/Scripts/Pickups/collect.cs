using UnityEngine;

public class collect : MonoBehaviour
{
    bool collected;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (collected) return;
        if (!col.CompareTag("Player")) return;

        ICollectible collectible = GetComponent<ICollectible>();
        if (collectible == null) return;

        collected = true;
        collectible.Collect();
    }
}
