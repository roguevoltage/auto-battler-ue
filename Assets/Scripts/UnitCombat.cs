using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class UnitCombat : MonoBehaviour
{
    [SerializeField] Unit _unit;

    [Header("Combat Stats")]
    [SerializeField] private float _currentAttackInterval;

    public WeaponDefinition Weapon => _unit.Definition.Weapon;

    public float GetAttackRange()
    {
        return Weapon.Range;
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
        _currentAttackInterval = Weapon.Interval;
    }

    public void AddCooldown(float seconds)
    {
        _currentAttackInterval += seconds;
    }

    public void Attack(Unit enemy)
    {
        if(Weapon.Projectile != null)
        {
            // Ranged: the projectile applies the damage when it lands
            Projectile.Launch(Weapon, _unit.transform.position, enemy);
        }
        else
        {
            // Melee: hit right away
            enemy.Health.TakeDamage(Weapon.Damage, Weapon.Pushback);
        }

        ResetAttackInterval();
    }

}
