using UnityEngine;
using System.Collections.Generic;

public class Shockwave : MonoBehaviour
{
    public ShockwaveDefinition Definition;
    public UnitSpawner Owner;

    [SerializeField] private Renderer _renderer;

    private float _elapsedTime;
    private MaterialPropertyBlock _propertyBlock;
    private List<Unit> _hitUnits = new List<Unit>();

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    void Start()
    {
        _propertyBlock = new MaterialPropertyBlock();
        Refresh();
    }

    void Update()
    {
        _elapsedTime += Time.deltaTime;

        if(_elapsedTime >= Definition.Duration)
        {
            Destroy(gameObject);
            return;
        }

        Refresh();
    }

    private void Refresh()
    {
        float progress = _elapsedTime / Definition.Duration;

        float radius = Mathf.Lerp(
            Definition.StartRadius,
            Definition.EndRadius,
            Definition.ExpansionCurve.Evaluate(progress)
        );
        // The sphere mesh has a diameter of 1, so scale it by the diameter
        transform.localScale = Vector3.one * radius * 2;

        Color color = Definition.Color;
        color.a = Mathf.Lerp(Definition.StartOpacity, Definition.EndOpacity, progress);

        _renderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetColor(BaseColorId, color);
        _renderer.SetPropertyBlock(_propertyBlock);

        HitEnemiesInRadius(radius);
    }

    private void HitEnemiesInRadius(float radius)
    {
        if(Owner == null)
            return;

        // Copy the list, because a unit that dies removes itself from it
        List<Unit> enemies = new List<Unit>(Owner.EnemySpawner.SpawnedUnits);

        foreach(Unit enemy in enemies)
        {
            if(_hitUnits.Contains(enemy))
                continue;

            if(Vector3.Distance(transform.position, enemy.transform.position) <= radius)
            {
                _hitUnits.Add(enemy);
                enemy.Combat.AddCooldown(Definition.UnitCooldown);
                enemy.Health.TakeDamage(Definition.UnitDamage, Definition.UnitPushback);
            }
        }
    }
}
