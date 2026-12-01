using UnityEngine;

public class UnitMovement : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    public Vector3 GetMoveDirection()
    {
        if(_unit.Spawner == Game.Instance.UnitSpawnerPlayer)
            return Vector3.right;
        else
            return Vector3.left;
    }

    public Vector3 GetPushbackDirection()
    {
        if(_unit.Spawner == Game.Instance.UnitSpawnerPlayer)
            return Vector3.left;
        else
            return Vector3.right;
    }


    public void MoveForward()
    {
        _unit.transform.Translate(GetMoveDirection() * _unit.Definition.MovementSpeed * Time.deltaTime);
    }


    public void PushBack(float pushbackDistance)
    {
        _unit.transform.Translate(GetPushbackDirection() * pushbackDistance); 
    }
}
