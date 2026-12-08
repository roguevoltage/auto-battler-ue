using System.Linq;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Buff Ability", menuName = "Ability Definitions/Buff")]
public class UnitAbilityDefinitionBuff : UnitAbilityDefinitionStatusEffect
{
    private List<Unit> PotentialTargets(Unit performer)
    {
        return performer.Spawner.SpawnedUnits
            .Where(t => t != null
                && IsInSameLane(performer, t)
                && IsInRange(performer, t)
                && t.Status.CanReceiveStatusEffect(StatusEffect)
            )
            .ToList();
    }

    public override bool CanBeExecuted(Unit performer)
    {
        return PotentialTargets(performer).Count > 0;
    }

    public override bool TryToPerform(Unit performer)
    {
        if(performer.Spawner.SpawnedUnits.Count == 0)
        {
            return false;
        }

        Unit target = PotentialTargets(performer)
            .OrderByDescending(t => Vector3.Distance(performer.Spawner.transform.position, t.transform.position))
            .FirstOrDefault();

        if(target != null)
        {
            ApplyStatusEffect(target);
            return true;
        }

        return false;
    }
}
