using UnityEngine;
using System.Collections.Generic;

public class Game : MonoBehaviour
{
    public static Game Instance;

    public UnitSpawner UnitSpawnerPlayer;
    public UnitSpawner UnitSpawnerCPU;

    public void Awake()
    {
        Instance = this;
    }

}
