using System.Linq;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Debuff Ability", menuName = "Ability Definitions/Debuff")]
public class UnitAbilityDefinitionDebuff : UnitAbilityDefinitionStatusEffect
{
    
    private List<Unit> PotentialTargets(Unit performer)
    {
        return performer.Spawner.EnemySpawner.SpawnedUnits
            .Where(x => x != null
                && x.Health.CurrentHealth > 0
                && IsInSameLane(performer, x)
                && IsInRange(performer, x)
                && x.Status.CanReceiveStatusEffect(StatusEffect)
            )
            .ToList();
    }

    public override bool CanBeExecuted(Unit performer)
    {
        return PotentialTargets(performer).Count > 0;
    }

    public override bool TryToPerform(Unit performer)
    {
        if(performer.Spawner.EnemySpawner.SpawnedUnits.Count == 0)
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
