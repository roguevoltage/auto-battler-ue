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
        
        if(_unit.Spawner == Game.Instance.UnitSpawnerRed)
            _renderer.material = _materialRed;
        else
            _renderer.material = _materialBlue;
    }
}
