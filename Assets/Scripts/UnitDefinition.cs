using UnityEngine;

[CreateAssetMenu(fileName = "NewUnitDefinition", menuName = "Unit Definition")]
public class UnitDefinition : ScriptableObject
{
    public string UnitName;
    public GameObject Prefab;

    [Header("Stats")]
    public float MaximumHealth;

    [Header("Combat")]
    public DamageType DamageType;
    public float AttackDamage;
    public float AttackRange;
    public float AttackPushback;
    public float AttackInterval;

    [Header("Movement")]
    public float MovementSpeed;
}
