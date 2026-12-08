using UnityEngine;
using System.Collections.Generic;

public class Game : MonoBehaviour
{
    public static Game Instance;

    public UnitSpawner UnitSpawnerPlayer;
    public UnitSpawner UnitSpawnerCPU;

    public List<Lane> Lanes = new List<Lane>();

    public void Awake()
    {
        Instance = this;
    }

    public Lane GetRandomLane()
    {
        if(Lanes.Count == 0)
            return null;

        return Lanes[Random.Range(0, Lanes.Count)];
    }

}
