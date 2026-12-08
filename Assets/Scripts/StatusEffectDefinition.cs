using UnityEngine;

[CreateAssetMenu(fileName = "NewStatusEffectDefinition", menuName = "StatusEffectDefinition")]
public class StatusEffectDefinition : ScriptableObject
{
    public string EffectName;
    public GameObject Prefab;
    public Sprite Icon;
    public float MaxDuration;

    [Header("Modifiers")]
    public float AttackSpeedModifier;
    public float MovementSpeedModifier;
}
