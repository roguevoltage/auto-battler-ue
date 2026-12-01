using UnityEngine;

[CreateAssetMenu(fileName = "NewShockwaveDefinition", menuName = "Shockwave Definition")]
public class ShockwaveDefinition : ScriptableObject
{
    public string ShockwaveName;
    public GameObject Prefab;

    [Header("Timing")]
    public float Duration = 1f;
    public bool Loop = true;

    [Header("Size")]
    public float StartRadius = 0.1f;
    public float EndRadius = 3f;
    public float Thickness = 1f;
    public AnimationCurve ExpansionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Look")]
    public Color Color = Color.white;
    [Range(0f, 1f)] public float StartOpacity = 1f;
    [Range(0f, 1f)] public float EndOpacity = 0f;
}
