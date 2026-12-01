using UnityEngine;

public class UnitMovement : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    public float GetMovementSpeed()
    {
        return _unit.Definition.MovementSpeed;
    }

    public void MoveForward()
    {
        Vector3 moveDirection;
        if(_unit.Spawner == Game.Instance.UnitSpawnerBlue)
        {
            moveDirection = Vector3.left;
        }
        else
        {
            moveDirection = Vector3.right;
        }

        _unit.transform.Translate(moveDirection * GetMovementSpeed() * Time.deltaTime);
    }

    public void PushBack(float pushbackDistance)
    {
        Vector3 pushbackDirection;
        if(_unit.Spawner == Game.Instance.UnitSpawnerBlue)
        {
            pushbackDirection = Vector3.right;
        }
        else
        {
            pushbackDirection = Vector3.left;
        }

        _unit.transform.Translate(pushbackDirection * pushbackDistance); 
    }
}
