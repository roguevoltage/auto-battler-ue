using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Manages the status effects (buffs and debuffs) applied to a unit.
/// </summary>
public class UnitStatus : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    public List<StatusEffect> StatusEffects = new List<StatusEffect>();

    public StatusEffectDefinition Buff => StatusEffectFactory.Instance.StatusEffectBuff;
    public StatusEffectDefinition Debuff => StatusEffectFactory.Instance.StatusEffectDebuff;

    public bool HasBuff => StatusEffects.Any(se => se.Definition == Buff);
    public bool HasDebuff => StatusEffects.Any(se => se.Definition == Debuff);

    public bool CanReceiveStatusEffect(StatusEffectDefinition statusEffect)
    {
        return !StatusEffects.Any(se => se.Definition == statusEffect);
    }

    public void AddStatusEffect(StatusEffect statusEffect)
    {
        // Buffs and debuffs cancel each other out
        if(statusEffect.Definition == Buff && HasBuff)
        {
            return;
        }
        else if(statusEffect.Definition == Debuff && HasDebuff)
        {
            return;
        }
        else if(statusEffect.Definition == Buff && HasDebuff)
        {
            var debuff = StatusEffects.FirstOrDefault(se => se.Definition == Debuff);
            if(debuff != null)
            {
                debuff.Kill();
            }
        }
        else if(statusEffect.Definition == Debuff && HasBuff)
        {
            var buff = StatusEffects.FirstOrDefault(se => se.Definition == Buff);
            if(buff != null)
            {
                buff.Kill();
            }
        }
        else
        {
            StatusEffects.Add(statusEffect);
            statusEffect.Unit = _unit;
            statusEffect.transform.SetParent(_unit.transform);
            statusEffect.transform.localPosition = Vector3.zero;
        }
    }

    public void RemoveStatusEffect(StatusEffect statusEffect)
    {
        if(StatusEffects.Contains(statusEffect))
        {
            StatusEffects.Remove(statusEffect);
        }
    }
}
