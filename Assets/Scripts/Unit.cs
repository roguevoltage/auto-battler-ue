using UnityEngine;

public class Unit : MonoBehaviour
{
    public UnitDefinition Definition;
    public Lane Lane;

    public bool IsPlayerUnit;
    [SerializeField] private UnitSpawner _spawner;
    public UnitSpawner Spawner
    {
        get
        {
            return _spawner;
        }
        set
        {
            _spawner = value;

            if(_spawner == Game.Instance.UnitSpawnerPlayer)
            {
                IsPlayerUnit = true;
            }
        }
    }

    public UnitHealth Health;
    public UnitBehaviour Behaviour;
    [SerializeField] private UnitMovement _movement;
    public UnitMovement Movement => _movement;

    [SerializeField] private UnitCombat _combat;
    public UnitCombat Combat => _combat;

    public UnitStatus Status;
}
