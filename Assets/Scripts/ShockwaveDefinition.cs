using UnityEngine;

[CreateAssetMenu(fileName = "NewShockwaveDefinition", menuName = "Shockwave Definition")]
public class ShockwaveDefinition : ScriptableObject
{
    public string ShockwaveName;
    public GameObject Prefab;

    [Header("Ability")]
    public float Cooldown = 8f;
    public float TriggerRange = 2.5f;

    [Header("Effect On Units")]
    public float UnitDamage = 1f;
    public float UnitCooldown = 1.5f;
    public float UnitPushback = 0.5f;

    [Header("Size")]
    public float Duration = 1f;
    public float StartRadius = 0.1f;
    public float EndRadius = 3f;
    public AnimationCurve ExpansionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Look")]
    public Color Color = Color.white;
    [Range(0f, 1f)] public float StartOpacity = 1f;
    [Range(0f, 1f)] public float EndOpacity = 0f;
}
