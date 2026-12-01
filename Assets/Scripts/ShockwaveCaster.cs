using UnityEngine;

public class ShockwaveCaster : MonoBehaviour
{
    public ShockwaveDefinition Definition;
    [SerializeField] private UnitSpawner _spawner;

    [SerializeField] private float _currentCooldown;

    void Update()
    {
        if(_currentCooldown > 0)
            _currentCooldown -= Time.deltaTime;

        if(CanCast())
            Cast();
    }

    public bool CanCast()
    {
        return _currentCooldown <= 0 && IsEnemyInRange();
    }

    public bool IsEnemyInRange()
    {
        foreach(Unit enemy in _spawner.EnemySpawner.SpawnedUnits)
        {
            if(Vector3.Distance(transform.position, enemy.transform.position) <= Definition.TriggerRange)
                return true;
        }

        return false;
    }

    public void Cast()
    {
        _currentCooldown = Definition.Cooldown;

        GameObject newGO = Instantiate(Definition.Prefab, transform.position, Quaternion.identity);
        newGO.GetComponent<Shockwave>().Owner = _spawner;
    }
}
