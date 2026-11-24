using UnityEngine;

public class Unit : MonoBehaviour
{
    public UnitSpawner Spawner;
    public UnitHealth Health;
    [SerializeField] private UnitMovement _movement;
    [SerializeField] private UnitCombat _combat;
}
