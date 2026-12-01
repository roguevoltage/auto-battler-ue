using UnityEngine;
using UnityEngine.Events;

public class UnitHealth : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    [SerializeField] private float _currentHealth;
    public float CurrentHealth => _currentHealth;

    /// <summary>
    /// Invoked when the unit takes damage. The first parameter is the amount of damage taken, and the second parameter is the remaining health.
    /// </summary>
    [HideInInspector] public UnityEvent<float, float> TookDamage = new UnityEvent<float, float>();

    void OnEnable()
    {
        _currentHealth = _unit.Definition.MaximumHealth;
    }

    public void TakeDamage(float damage, float pushbackDistance)
    {
        _currentHealth -= damage;

        _unit.Movement.PushBack(pushbackDistance);

        TookDamage.Invoke(damage, _currentHealth);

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
