using UnityEngine;

public abstract class ActiveSpellController : SpellSystem
{
    protected KeyCode castKey = KeyCode.None;

    public void SetCastKey(KeyCode key)
    {
        castKey = key;
    }

    protected override void Start()
    {
        base.Start();
        currentCooldown = 0f; // arranca disponible
    }

    protected override void Update()
    {
        // OJO: no llamamos a base.Update(), si no dispararía solo como un pasivo.
        if (currentCooldown > 0f)
        {
            currentCooldown -= Time.deltaTime;
        }

        if (currentCooldown <= 0f && WantsToCast())
        {
            Cast();
        }
    }

    protected virtual bool WantsToCast()
    {
        return castKey != KeyCode.None && Input.GetKeyDown(castKey);
    }
}