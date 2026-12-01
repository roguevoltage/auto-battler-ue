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

}
