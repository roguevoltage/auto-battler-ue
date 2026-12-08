using UnityEngine;

public class StatusEffect : MonoBehaviour
{
    public StatusEffectDefinition Definition;
    public Unit Unit;

    [SerializeField] private float _currentDuration;

    void Start()
    {
        _currentDuration = Definition.MaxDuration;
    }

    void Update()
    {
        _currentDuration -= Time.deltaTime;
        if(_currentDuration <= 0)
        {
            Kill();
        }
    }

    public void Kill()
    {
        Unit.Status.RemoveStatusEffect(this);
        Destroy(gameObject);
    }
}
