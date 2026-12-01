using UnityEngine;

public class Shockwave : MonoBehaviour
{
    public ShockwaveDefinition Definition;

    [SerializeField] private Renderer _renderer;

    private float _elapsedTime;
    private MaterialPropertyBlock _propertyBlock;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    void OnEnable()
    {
        _propertyBlock = new MaterialPropertyBlock();
        _elapsedTime = 0;
        Refresh();
    }

    void Update()
    {
        _elapsedTime += Time.deltaTime;

        if(_elapsedTime >= Definition.Duration)
        {
            if(Definition.Loop)
            {
                _elapsedTime = 0;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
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
        transform.localScale = new Vector3(radius, Definition.Thickness, radius);

        Color color = Definition.Color;
        color.a = Mathf.Lerp(Definition.StartOpacity, Definition.EndOpacity, progress);

        _renderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetColor(BaseColorId, color);
        _renderer.SetPropertyBlock(_propertyBlock);
    }
}
