using UnityEngine;

/// <summary>
/// Factory class for creating status effect instances.
/// </summary>
public class StatusEffectFactory : MonoBehaviour
{
    public static StatusEffectFactory Instance;

    [Header("Status Effect Prefabs")]
    public StatusEffectDefinition StatusEffectBuff;
    public StatusEffectDefinition StatusEffectDebuff;

    void Awake()
    {
        Instance = this;
    }

    public StatusEffect SpawnStatusEffect(StatusEffectDefinition definition)
    {
        StatusEffect statusEffect = Instantiate(definition.Prefab).GetComponent<StatusEffect>();
        statusEffect.Definition = definition;
        return statusEffect;
    }

}
