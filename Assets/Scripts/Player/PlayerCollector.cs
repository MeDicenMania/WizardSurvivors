using System.Collections.Generic;
using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    public float pullSpeed = 10f;

    PlayerStats player;
    CircleCollider2D playerCollector;

    readonly List<Transform> attracted = new List<Transform>();

    void Start()
    {
        player = FindAnyObjectByType<PlayerStats>();
        playerCollector = GetComponent<CircleCollider2D>();
    }

    void Update()
    {
        playerCollector.radius = player.CurrentMagnet;
        PullAttracted();
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        ICollectible collectible = col.GetComponentInParent<ICollectible>();
        if (collectible == null) return;

        Transform t = (collectible as MonoBehaviour).transform;
        if (!attracted.Contains(t))
            attracted.Add(t);
    }

    void PullAttracted()
    {
        Vector3 target = player.transform.position;

        for (int i = attracted.Count - 1; i >= 0; i--)
        {
            // Unity detecta objetos destruidos con este == null
            if (attracted[i] == null)
            {
                attracted.RemoveAt(i);
                continue;
            }

            attracted[i].position = Vector3.MoveTowards(
                attracted[i].position, target, pullSpeed * Time.deltaTime);
        }
    }
}