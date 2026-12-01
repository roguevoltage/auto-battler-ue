using UnityEngine;

// How a projectile looks and flies. Damage comes from the weapon that fires it.
[CreateAssetMenu(fileName = "NewProjectileDefinition", menuName = "Projectile Definition")]
public class ProjectileDefinition : ScriptableObject
{
    [Header("Flight")]
    public float Speed = 4f;
    public float ArcHeight = 1f;

    [Header("Look")]
    public float Size = 0.15f;
    public Color TrailColor = Color.white;
    public float TrailTime = 0.3f;
}
