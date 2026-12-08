using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class UnitBehaviour : MonoBehaviour
{
    [SerializeField] Unit _unit;

    public void Update()
    {
        if(_unit.Combat.IsOnCooldown())
            return;

        MakeDecision();
    }

    public void MakeDecision()
    {
        if(_unit.Definition.Ability.CanBeExecuted(_unit))
        {
            if(_unit.Definition.Ability.TryToPerform(_unit) == true)
            {
                _unit.Combat.SetCooldown(_unit.Definition.Ability.MaxCooldown);
            }
        }
        else
        {
            _unit.Movement.MoveForward();
        }
    }

}
