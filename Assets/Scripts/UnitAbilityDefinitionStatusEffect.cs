using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public abstract class UnitAbilityDefinitionStatusEffect : UnitAbilityDefinition
{
    // Status effect specific properties
    public StatusEffectDefinition StatusEffect;

    protected void ApplyStatusEffect(Unit target)
    {
        if(target != null && StatusEffect != null)
        {
            StatusEffect newStatusEffect = StatusEffectFactory.Instance.SpawnStatusEffect(StatusEffect);
            target.Status.AddStatusEffect(newStatusEffect);
        }
    }
}