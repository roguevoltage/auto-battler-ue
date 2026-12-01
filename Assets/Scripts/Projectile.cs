using UnityEngine;

// A small sphere that flies in an arc to a target unit, leaving a fading line behind it.
// It is built entirely from code, so no prefab is needed.
// Its look and flight come from the ProjectileDefinition, its damage from the WeaponDefinition that fired it.
public class Projectile : MonoBehaviour
{
    private WeaponDefinition _weapon;
    private ProjectileDefinition _definition;
    private Unit _target;

    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    private float _duration;
    private float _elapsedTime;
    private bool _landed;

    private TrailRenderer _trail;

    public static void Launch(WeaponDefinition weapon, Vector3 startPosition, Unit target)
    {
        GameObject projectileObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectileObject.name = "Projectile (" + weapon.Projectile.name + ")";
        Destroy(projectileObject.GetComponent<Collider>());

        Projectile projectile = projectileObject.AddComponent<Projectile>();
        projectile.Setup(weapon, startPosition, target);
    }

    private void Setup(WeaponDefinition weapon, Vector3 startPosition, Unit target)
    {
        _weapon = weapon;
        _definition = weapon.Projectile;
        _target = target;

        _startPosition = startPosition;
        _targetPosition = target.transform.position;
        _duration = Vector3.Distance(_startPosition, _targetPosition) / _definition.Speed;

        transform.position = _startPosition;
        transform.localScale = Vector3.one * _definition.Size;

        // The line that follows the sphere and fades out
        _trail = gameObject.AddComponent<TrailRenderer>();
        _trail.time = _definition.TrailTime;
        _trail.startWidth = _definition.Size * 0.5f;
        _trail.endWidth = 0f;
        _trail.material = new Material(Shader.Find("Sprites/Default"));
        _trail.startColor = _definition.TrailColor;
        Color endColor = _definition.TrailColor;
        endColor.a = 0f;
        _trail.endColor = endColor;
    }

    void Update()
    {
        if(_landed)
            return;

        // Follow the target while it is alive
        if(_target != null)
            _targetPosition = _target.transform.position;

        _elapsedTime += Time.deltaTime;
        float progress = _duration > 0 ? Mathf.Clamp01(_elapsedTime / _duration) : 1f;

        // Straight line from start to target, plus a parabola for the arc (highest at the middle)
        Vector3 position = Vector3.Lerp(_startPosition, _targetPosition, progress);
        position.y += 4f * _definition.ArcHeight * progress * (1f - progress);
        transform.position = position;

        if(progress >= 1f)
            Land();
    }

    private void Land()
    {
        _landed = true;

        if(_target != null)
            _target.Health.TakeDamage(_weapon.Damage, _weapon.Pushback);

        // Hide the sphere but let the line finish fading before removing everything
        GetComponent<Renderer>().enabled = false;
        _trail.emitting = false;
        Destroy(gameObject, _trail.time);
    }
}
