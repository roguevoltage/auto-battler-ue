using UnityEngine;
using System.Collections.Generic;

public class Game : MonoBehaviour
{
    public static Game Instance;

    public UnitSpawner UnitSpawnerRed;
    public UnitSpawner UnitSpawnerBlue;


    public void Awake()
    {
        Instance = this;
    }

    public List<Unit> GetAllUnits()
    {
        List<Unit> allUnits = new List<Unit>();
        allUnits.AddRange(UnitSpawnerRed.SpawnedUnits);
        allUnits.AddRange(UnitSpawnerBlue.SpawnedUnits);
        return allUnits;
    }

}
