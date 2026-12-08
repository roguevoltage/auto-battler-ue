using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class UnitCombat : MonoBehaviour
{
    [SerializeField] Unit _unit;

    [Header("Combat Stats")]
    [SerializeField] private float _currentAttackInterval;

    public bool IsOnCooldown()
    {
        return _currentAttackInterval > 0;
    }

    public void SetCooldown(float cooldown)
    {
        _currentAttackInterval = cooldown;
    }

    void Update()
    {
        if(_currentAttackInterval > 0)
            _currentAttackInterval -= Time.deltaTime;
    }


}
