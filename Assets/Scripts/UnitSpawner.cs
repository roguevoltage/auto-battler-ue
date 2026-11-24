using UnityEngine;
using System.Collections.Generic;

public class UnitSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _unitPrefab;

    public float CurrentSpawnInterval;
    public float MaxSpawnInterval;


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
        GameObject go = Instantiate(_unitPrefab, transform.position, Quaternion.identity);

        Unit spawnedUnit = go.GetComponent<Unit>();
        spawnedUnit.Spawner = this;
        SpawnedUnits.Add(spawnedUnit);
    }

    public void RemoveUnit(Unit unit)
    {
        if(SpawnedUnits.Contains(unit))
            SpawnedUnits.Remove(unit);
    }


}
