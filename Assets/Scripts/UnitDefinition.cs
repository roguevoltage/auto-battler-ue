using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewUnitDefinition", menuName = "Unit Definition")]
public class UnitDefinition : ScriptableObject
{
    public string UnitName;
    public GameObject Prefab;

    [Header("Stats")]
    public float MaximumHealth;

    [Header("Combat")]
    public UnitAbilityDefinition Ability;

    [Header("Movement")]
    public float MovementSpeed;
}
