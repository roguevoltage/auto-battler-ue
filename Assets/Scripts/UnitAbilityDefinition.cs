using UnityEngine;

public abstract class UnitAbilityDefinition : ScriptableObject
{
    // Unit ability properties
    public string UnitAbilityName;
    public Sprite Icon;
    public float MaxCooldown;
    public float Range;

    public virtual bool CanBeExecuted(Unit performer)
    {
        return false;
    }

    protected bool IsInRange(Unit performer, Unit target)
    {
        return Vector3.Distance(performer.transform.position, target.transform.position) <= Range;
    }

    public virtual bool TryToPerform(Unit unit)
    {
        return false;
    }
}
