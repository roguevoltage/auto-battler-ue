using UnityEngine;

public class UnitRenderer : MonoBehaviour
{
    [SerializeField] private Unit _unit;


    private Renderer _renderer;

    [SerializeField] private Material _materialRed;
    [SerializeField] private Material _materialBlue;

    public void Start()
    {
        SetMaterial();
    }

    private void SetMaterial()
    {
        _renderer = GetComponent<Renderer>();
        _renderer.material = GetMaterial();
    }

    private Material GetMaterial()
    {
        if(_unit.IsPlayerUnit)
            return _materialRed;
        else
            return _materialBlue;
    }
}
