using UnityEngine;

public class UnitHealth : MonoBehaviour
{
    [SerializeField] private Unit _unit;

    public int MaxHealth;
    [SerializeField] private int _currentHealth;
    public int CurrentHealth => _currentHealth;


    void Start()
    {
        _currentHealth = MaxHealth;
    }


    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        if(_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
        _unit.Spawner.RemoveUnit(_unit);
    }
}
