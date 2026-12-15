using UnityEngine;

public class UnitVFX : MonoBehaviour
{
    public Unit Unit;
    public ParticleSystem DamageVFXArrow;
    public ParticleSystem DamageVFXBlade;

    void Start()
    {
        Unit.Health.OnDamage.AddListener(PlayDamageVFX);
    }

    public void PlayDamageVFX(Attack incomingAttack, float remainingHealth)
    {
        if(DamageVFXArrow != null
            && incomingAttack.DamageType == DamageType.Arrow
        )
        {
            DamageVFXArrow.Play();
        }
        else if(DamageVFXBlade != null
            && incomingAttack.DamageType == DamageType.Blade   
        )
        {
            DamageVFXBlade.Play();
        }
    }

    private void OnDestroy()
    {
        Unit.Health.OnDamage.RemoveListener(PlayDamageVFX);
    }
}
