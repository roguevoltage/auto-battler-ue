using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class UnitCombat : MonoBehaviour
{
    [SerializeField] Unit _unit;

    [Header("Combat Stats")]
    [SerializeField] private float _currentAttackInterval;

    public float GetAttackRange()
    {
        return _unit.Definition.AttackRange;
    }

    public bool IsOnCooldown()
    {
        return _currentAttackInterval > 0;
    }

    public void Start()
    {
        ResetAttackInterval();
    }

    void Update()
    {
        if(_currentAttackInterval > 0)
            _currentAttackInterval -= Time.deltaTime;
    }

    public void ResetAttackInterval()
    {
        _currentAttackInterval = _unit.Definition.AttackInterval;
    }

    public void AddCooldown(float seconds)
    {
        _currentAttackInterval += seconds;
    }

    public void Attack(Unit enemy)
    {
        enemy.Health.TakeDamage(
            _unit.Definition.AttackDamage,
            _unit.Definition.AttackPushback
        );
        
        ResetAttackInterval();
    }

}
