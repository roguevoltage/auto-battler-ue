using UnityEngine;

[CreateAssetMenu(fileName = "NewUnitDefinition", menuName = "Unit Definition")]
public class UnitDefinition : ScriptableObject
{
    public string UnitName;
    public GameObject Prefab;

    [Header("Stats")]
    public float MaximumHealth;

    [Header("Combat")]
    public WeaponDefinition Weapon;

    [Header("Movement")]
    public float MovementSpeed;
}
