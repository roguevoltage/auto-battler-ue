using UnityEngine;

public class DefineRace : MonoBehaviour
{
    [SerializeField] Unit unit;
    public bool playerUnit;
    void Start()
    {
        if(unit.Spawner.playerTower)
        {
            playerUnit = true;
        }
    }
}
