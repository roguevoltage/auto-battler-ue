using UnityEngine;
using UnityEngine.UI;

public class UnitHealthBar : MonoBehaviour
{
    [SerializeField] private Unit _unit;
    [SerializeField] private Slider _healthBar;

    void Start()
    {
        _healthBar.maxValue = _unit.Definition.MaximumHealth;
        _healthBar.value = _unit.Health.CurrentHealth;


        _unit.Health.OnDamage.AddListener(RefreshHealthBar);
    }


    private void RefreshHealthBar(Attack incomingAttack, float currentHealth)
    {
        _healthBar.value = currentHealth;
    }



    private void OnDestroy()
    {
        _unit.Health.OnDamage.RemoveListener(RefreshHealthBar);
    }
}
