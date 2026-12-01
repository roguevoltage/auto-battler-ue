using UnityEngine;

public class Unit : MonoBehaviour
{
    public UnitDefinition Definition;
    public UnitSpawner Spawner;
    public UnitHealth Health;
    public UnitBehaviour Behaviour;
    [SerializeField] private UnitMovement _movement;
    public UnitMovement Movement => _movement;
    public DefineRace Race;
    [SerializeField] private UnitCombat _combat;
    public UnitCombat Combat => _combat;
}
