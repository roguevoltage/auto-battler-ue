using UnityEngine;

public class UnitHealth : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    [SerializeField] private float _currentHealth;
    public float CurrentHealth => _currentHealth;


    void Start()
    {
        _currentHealth = _unit.Definition.Health;
    }


    public void TakeDamage(float damage, float pushbackDistance)
    {
        _currentHealth -= damage;
        _unit.Movement.PushBack(pushbackDistance);

        if(_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
        }
    }

    private void Die()
    {
        _unit.Spawner.RemoveUnit(_unit);
        Destroy(_unit.gameObject);
    }
}
