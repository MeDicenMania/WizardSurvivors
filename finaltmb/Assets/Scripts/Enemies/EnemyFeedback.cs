using UnityEngine;

public class EnemyHitFeedback : MonoBehaviour
{
    [System.Serializable]
    public struct ElementEffect
    {
        public Element element;
        public GameObject prefab;
        public float lifetime;     // lo que dura la animación
    }

    [SerializeField] SpriteRenderer sr;
    [SerializeField] Material flashMaterial;
    [SerializeField] float flashTime = 0.08f;
    [SerializeField] ElementEffect[] effects;

    Material originalMaterial;
    float flashEnd;
    bool flashing;

    void Awake()
    {
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.sharedMaterial;
    }

    void OnEnable()
    {
        EndFlash();   // por si el enemigo vuelve del pool a medio parpadeo
    }

    public void Play(Element element)
    {
        // Parpadeo
        sr.sharedMaterial = flashMaterial;
        flashing = true;
        flashEnd = Time.time + flashTime;

        // Efecto según el elemento
        foreach (ElementEffect e in effects)
        {
            if (e.element != element || e.prefab == null) continue;

            GameObject fx = Instantiate(e.prefab, transform.position, Quaternion.identity);
            Destroy(fx, e.lifetime);
            break;
        }
    }

    void Update()
    {
        if (flashing && Time.time >= flashEnd)
            EndFlash();
    }

    void EndFlash()
    {
        flashing = false;
        if (sr != null) sr.sharedMaterial = originalMaterial;
    }
}