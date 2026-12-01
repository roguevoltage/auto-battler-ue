using UnityEngine;

// What a unit attacks with. Leave Projectile empty for a melee weapon.
[CreateAssetMenu(fileName = "NewWeaponDefinition", menuName = "Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    public string WeaponName;

    [Header("Attack")]
    public float Damage;
    public float Range;
    public float Pushback;
    public float Interval;

    [Header("Ranged (leave empty for melee)")]
    public ProjectileDefinition Projectile;
}
