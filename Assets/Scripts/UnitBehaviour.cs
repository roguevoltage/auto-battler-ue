using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class UnitBehaviour : MonoBehaviour
{
    [SerializeField] Unit _unit;

    public List<Unit> GetEnemiesInRange()
    {
        List<Unit> unitsInRange = new List<Unit>();

        foreach(Unit otherUnit in _unit.Spawner.EnemySpawner.SpawnedUnits)
        {
            if(Vector3.Distance(_unit.transform.position, otherUnit.transform.position) <= _unit.Combat.GetAttackRange())
            {
                unitsInRange.Add(otherUnit);
            }
        }

        return unitsInRange;
    }

    public void Update()
    {
        MakeDecision();
    }

    public void MakeDecision()
    {
        if(_unit.Combat.IsOnCooldown())
            return;

        List<Unit> enemiesInRange = GetEnemiesInRange()
            .OrderBy(u => Vector3.Distance(_unit.transform.position, u.transform.position))
            .ToList();

        if(enemiesInRange.Count > 0)
        {
            _unit.Combat.Attack(enemiesInRange[0]);
        }
        else
        {
            _unit.Movement.MoveForward();
        }
    }

}
