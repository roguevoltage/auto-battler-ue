using System.Linq;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewAbilityDefinitionPhysical", menuName = "Ability Definitions/Ability Physical")]
public class UnitAbilityDefinitionPhysical : UnitAbilityDefinition
{
    // Physical attack specific properties
    public float Damage;
    public float Knockback;

    private List<Unit> PotentialTargets(Unit performer)
    {
        return performer.Spawner.EnemySpawner.SpawnedUnits
            .Where(x => x != null
                && x.Health.CurrentHealth > 0
                && IsInSameLane(performer, x)
                && IsInRange(performer, x)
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
            .OrderByDescending(x => x.transform.position.x)
            .FirstOrDefault();

        if(target != null)
        {
            target.Health.TakeDamage(Damage, Knockback);
            return true;
        }

        return false;
    }
}
