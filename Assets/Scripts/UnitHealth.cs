using UnityEngine;
using UnityEngine.Events;
using TMPro;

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
        if(_unit.Race.playerUnit == false && _unit.Spawner.moneyManager != false)
        {
            _unit.Spawner.moneyManager.GetMoney();
        }
        _unit.Spawner.RemoveUnit(_unit);
        Destroy(_unit.gameObject);
    }
}
