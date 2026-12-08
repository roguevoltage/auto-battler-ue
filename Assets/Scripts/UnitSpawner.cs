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
        Lane lane = Game.Instance.GetRandomLane();
        Vector3 spawnPosition = transform.position;
        if(lane != null)
            spawnPosition.z = lane.transform.position.z;

        GameObject newGO = Instantiate(GetPrefabToSpawn(), spawnPosition, Quaternion.identity);

        Unit spawnedUnit = newGO.GetComponent<Unit>();
        spawnedUnit.Spawner = this;
        spawnedUnit.Lane = lane;
        SpawnedUnits.Add(spawnedUnit);
    }

    public GameObject GetPrefabToSpawn()
    {
        if(UnitDefinitions.Count == 0)
            return null;

        int randomIndex = Random.Range(0, UnitDefinitions.Count);
        return UnitDefinitions[randomIndex].Prefab;
    }

    public void RemoveUnit(Unit unit)
    {
        if(SpawnedUnits.Contains(unit))
            SpawnedUnits.Remove(unit);
    }
}
