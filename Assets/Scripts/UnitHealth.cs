using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UnitHealth : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    [SerializeField] private float _currentHealth;
    public float CurrentHealth => _currentHealth;

    [HideInInspector] public UnityEvent<Attack, float> OnDamage = new UnityEvent<Attack, float>();

    void OnEnable()
    {
        _currentHealth = _unit.Definition.MaximumHealth;
    }

    public void TakeDamage(Attack attack)
    {
        _currentHealth -= attack.DamageValue;

        _unit.Movement.PushBack(attack.PushbackDistance);

        OnDamage.Invoke(attack, _currentHealth);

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
