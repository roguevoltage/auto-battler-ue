using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class UnitCombat : MonoBehaviour
{
    [SerializeField] Unit _unit;


    [Header("Combat Stats")]
    public int AttackDamage;
    public float AttackRange;
    [SerializeField] private float _currentAttackInterval;
    public float MaxAttackInterval;

    private UnitSpawner GetSpawner() => _unit.Spawner;

    public List<Unit> GetEnemiesInRange()
    {
        return Game.Instance.GetAllUnits()
            .Where(unit => unit.Spawner != GetSpawner() 
                && Vector3.Distance(transform.position, unit.transform.position) <= AttackRange)
            .ToList();
    }

    public void Start()
    {
        ResetAttackInterval();
    }

    // Update is called once per frame
    void Update()
    {
        _currentAttackInterval -= Time.deltaTime;
        CheckForAttack();
    }

    public void ResetAttackInterval()
    {
        _currentAttackInterval = MaxAttackInterval;
    }

    public void CheckForAttack()
    {
        List<Unit> enemiesInRange = GetEnemiesInRange();
        if(_currentAttackInterval <= 0 && enemiesInRange.Count > 0)
        {
            Attack(enemiesInRange[0]);
            ResetAttackInterval();
        }
    }
    public void Attack(Unit enemy)
    {
        enemy.Health.TakeDamage(AttackDamage);
    }

}
