using UnityEngine;
using System.Collections.Generic;

public class UnitSpawner : MonoBehaviour
{
    public UnitSpawner EnemySpawner;

    public float CurrentSpawnInterval;
    public float MaxSpawnInterval;

    public List<UnitDefinition> UnitDefinitions = new List<UnitDefinition>();


    public List<Unit> SpawnedUnits = new List<Unit>();


    public void Update()
    {
        CurrentSpawnInterval -= Time.deltaTime;
        CheckForUnitSpawn();
    }

    public void ResetSpawnInterval()
    {
        CurrentSpawnInterval = MaxSpawnInterval;
    }

    public void CheckForUnitSpawn()
    {
        if(CurrentSpawnInterval <= 0)
        {
            SpawnUnit();
            ResetSpawnInterval();
        }
    }

    public void SpawnUnit()
    {
        GameObject prefabToSpawn;
        float randomValue = Random.value;
        if(randomValue < 0.5f)
            prefabToSpawn = UnitDefinitions[0].Prefab;
        else
            prefabToSpawn = UnitDefinitions[1].Prefab;

        GameObject newGO = Instantiate(prefabToSpawn, transform.position, Quaternion.identity);

        Unit spawnedUnit = newGO.GetComponent<Unit>();
        spawnedUnit.Spawner = this;
        SpawnedUnits.Add(spawnedUnit);
    }

    public void RemoveUnit(Unit unit)
    {
        if(SpawnedUnits.Contains(unit))
            SpawnedUnits.Remove(unit);
    }
}
