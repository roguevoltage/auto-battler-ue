using UnityEngine;
using System.Collections;

public class UnitRenderer : MonoBehaviour
{
    [SerializeField] private Unit _unit;


    private Renderer _renderer;

    [SerializeField] private Material _materialRed;
    [SerializeField] private Material _materialBlue;

    [Header("Hit Flash")]
    [SerializeField] private float _hitFlashDuration = 0.15f;
    [SerializeField, Range(0f, 1f)] private float _hitFlashWhiteness = 0.5f;

    private Color _normalColor;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    public void Start()
    {
        SetMaterial();

        _unit.Health.TookDamage.AddListener(OnTookDamage);
    }


    private void SetMaterial()
    {
        _renderer = GetComponent<Renderer>();

        if(_unit.Spawner == Game.Instance.UnitSpawnerPlayer)
            _renderer.material = _materialRed;
        else
            _renderer.material = _materialBlue;

        _normalColor = _renderer.material.GetColor(BaseColorId);
    }

    private void OnTookDamage(float damage, float remainingHealth)
    {
        StopAllCoroutines();
        StartCoroutine(HitFlash());
    }

    // Tint the unit towards white for a moment, then go back to its normal color
    private IEnumerator HitFlash()
    {
        _renderer.material.SetColor(BaseColorId, Color.Lerp(_normalColor, Color.white, _hitFlashWhiteness));
        yield return new WaitForSeconds(_hitFlashDuration);
        _renderer.material.SetColor(BaseColorId, _normalColor);
    }

    private void OnDestroy()
    {
        _unit.Health.TookDamage.RemoveListener(OnTookDamage);
    }
}
