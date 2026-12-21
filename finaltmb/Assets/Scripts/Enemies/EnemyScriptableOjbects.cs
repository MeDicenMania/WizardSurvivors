using UnityEngine;



[CreateAssetMenu(fileName = "EnemyScriptableObject", menuName = "ScriptableObjects/Enemies" ) ]
public class EnemyScriptableOjbects : ScriptableObject
{
    [SerializeField]
    float moveSpeed;
    public float MoveSpeed { get => moveSpeed; private set => moveSpeed = value; }

    [SerializeField]
    float maxHealth;
    public float MaxHealth { get => maxHealth; private set => maxHealth = value; }

    [SerializeField]
     float damage;
    public float Damage { get => damage; private set => damage = value; }

    [SerializeField]
    Element element;

    public Element Element { get => element; private set => element = value; }


}
