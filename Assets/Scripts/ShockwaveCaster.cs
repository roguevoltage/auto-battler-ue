using UnityEngine;

public class ShockwaveCaster : MonoBehaviour
{
    public ShockwaveDefinition Definition;
    [SerializeField] private UnitSpawner _spawner;

    public float Resources;
    [SerializeField] private float _currentCooldown;

    void Start()
    {
        _currentCooldown = Definition.Cooldown;
    }

    void Update()
    {
        if(_currentCooldown > 0)
            _currentCooldown -= Time.deltaTime;

        if(CanCast())
            Cast();
    }

    public bool CanCast()
    {
        return _currentCooldown <= 0 && Resources >= Definition.ResourceCost;
    }

    public void Cast()
    {
        Resources -= Definition.ResourceCost;
        _currentCooldown = Definition.Cooldown;

        GameObject newGO = Instantiate(Definition.Prefab, transform.position, Quaternion.identity);
        newGO.GetComponent<Shockwave>().Owner = _spawner;
    }
}
