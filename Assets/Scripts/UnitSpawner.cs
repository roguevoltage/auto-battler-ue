using UnityEngine;
using System.Collections.Generic;

public class UnitSpawner : MonoBehaviour
{
    public UnitSpawner EnemySpawner;

    public float CurrentSpawnInterval;
    public float MaxSpawnInterval;

    public float level;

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
        GameObject newGO = Instantiate(GetPrefabToSpawn(), transform.position, Quaternion.identity);

        Unit spawnedUnit = newGO.GetComponent<Unit>();
        spawnedUnit.Spawner = this;
        SpawnedUnits.Add(spawnedUnit);
        level++;
    }

    public GameObject GetPrefabToSpawn()
    {
        float randomValue = Random.value;
        if(randomValue < 0.5f)
            return UnitDefinitions[0].Prefab;
        else
            return UnitDefinitions[1].Prefab;
    }

    public void RemoveUnit(Unit unit)
    {
        if(SpawnedUnits.Contains(unit))
            SpawnedUnits.Remove(unit);
    }
}
