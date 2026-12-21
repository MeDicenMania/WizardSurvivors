using UnityEngine;
using System.Collections;

public class FireDash : ActiveSpellController
{

    [SerializeField] float trailSpacing = 0.6f;   // distancia entre zonas
    [SerializeField] float trailLifetime = 2f;
    [SerializeField] float trailRadius = 0.8f;

    bool sprinting;
    float speedBonus;

    protected override void Cast()
    {
        if (sprinting) return;
        base.Cast();
        StartCoroutine(SprintRoutine());
    }

    IEnumerator SprintRoutine()
    {
        sprinting = true;

        IDamageSource damage = BuildDamageSource();   // se arma una vez por sprint

        speedBonus = playerStats.CurrentMoveSpeed * (spellData.Speed - 1f);
        playerStats.CurrentMoveSpeed += speedBonus;

        Vector3 lastPos = playerStats.transform.position;
        float end = Time.time + spellData.Pierce;

        while (Time.time < end)
        {
            Vector3 pos = playerStats.transform.position;

            if (Vector3.Distance(pos, lastPos) >= trailSpacing)
            {
                SpawnZone(pos, damage);
                lastPos = pos;
            }
            yield return null;
        }

        EndSprint();
    }

    void SpawnZone(Vector3 pos, IDamageSource damage)
    {
        GameObject go = Instantiate(spellData.Prefab, pos, Quaternion.identity);
        FireTrail zone = go.GetComponent<FireTrail>();

        if (zone == null)
        {
            Debug.LogError($"El prefab {spellData.Prefab.name} no tiene FireTrailZone.");
            Destroy(go);
            return;
        }

        zone.Init(damage, trailRadius, trailLifetime);
    }

    void EndSprint()
    {
        if (!sprinting) return;
        sprinting = false;
        playerStats.CurrentMoveSpeed -= speedBonus;
    }

    void OnDestroy()
    {
        if (playerStats != null) EndSprint();
    }
}
