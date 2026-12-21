using UnityEngine;

public class ActiveFireSpell : ActiveSpellController
{
    protected override void Cast()
    {
        base.Cast();

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;

        GameObject spawned = Instantiate(spellData.Prefab, mouseWorld, Quaternion.identity);
        FireballArea fireball = spawned.GetComponent<FireballArea>();

        if (fireball == null)
        {
            Debug.LogError($"El prefab {spellData.Prefab.name} no tiene FireballArea.");
            Destroy(spawned);
            return;
        }

        fireball.Explode(BuildDamageSource(), spellData.Pierce);
    }
}