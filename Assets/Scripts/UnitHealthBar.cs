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


        _unit.Health.TookDamage.AddListener(RefreshHealthBar);
    }

    private void RefreshHealthBar(float damage, float remainingHealth)
    {
        _healthBar.value = remainingHealth;
    }

    private void OnDestroy()
    {
        _unit.Health.TookDamage.RemoveListener(RefreshHealthBar);
    }
}
