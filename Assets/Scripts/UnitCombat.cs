using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public enum DamageType
{
    Arrow,
    Blade
}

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

    public void Attack(Unit enemy)
    {
        Attack attackObject = new Attack();
        attackObject.Attacker = _unit;
        attackObject.DamageType = _unit.Definition.DamageType;
        attackObject.Timestamp = System.DateTime.Now;
        attackObject.DamageValue = _unit.Definition.AttackDamage;
        attackObject.PushbackDistance = _unit.Definition.AttackPushback;


        enemy.Health.TakeDamage(attackObject);

        // enemy.Health.TakeDamage(
        //     _unit.Definition.AttackDamage,
        //     _unit.Definition.AttackPushback
        // );
        

        ResetAttackInterval();
    }

}
