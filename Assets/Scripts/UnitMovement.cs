using UnityEngine;

public enum Direction
{
    left,
    right
}

public class UnitMovement : MonoBehaviour
{
    [SerializeField] private Unit _unit;
    [SerializeField] private Direction _direction;
    [SerializeField] private float _movementSpeed;

    public void Update()
    {
        if(_direction == Direction.left)
        {
            _unit.transform.Translate(Vector3.left * _movementSpeed * Time.deltaTime);
        }
        else if(_direction == Direction.right)
        {
            _unit.transform.Translate(Vector3.right * _movementSpeed * Time.deltaTime);
        }
    }
}
