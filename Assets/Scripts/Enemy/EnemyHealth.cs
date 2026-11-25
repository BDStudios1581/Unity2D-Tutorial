using Cinemachine;
using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour,IDamageable
{
    [SerializeField] private float _maxHealth = 3f;
    [SerializeField] private ScreenShakeProfile profile;
    [SerializeField] private AudioClip[] damageSoundClips;

    private float _currentHealth;

    private HealthBar _healthbar;

    private DamageFlash _damageFlash;

    public bool HasTakenDamage { get; set; }

    private CinemachineImpulseSource impulseSource;


    private void Start()
    {
        _currentHealth = _maxHealth;

        impulseSource = GetComponent<CinemachineImpulseSource>();


        _healthbar = GetComponentInChildren<HealthBar>();

        _damageFlash = GetComponent<DamageFlash>();
    }
    public void Damage(float damageAmount)
    {
        //CameraShakeManager.instance.CameraShake(impulseSource);
        CameraShakeManager.instance.ScreenShakeFromProfile(profile, impulseSource);

        HasTakenDamage = true;

        _currentHealth -= damageAmount;

        // AudioSource.PlayClipAtPoint(damageSoundClip,transform.position,1f);
        // SoundFxManager.instance.PlaySoundFXCLip(damageSoundClips[0], transform, 1f);
        SoundFxManager.instance.PlayRandomSoundFXCLip(damageSoundClips, transform, 1f);


        //update Health bar
        // _healthbar.UpdateHealthBar(_maxHealth, _currentHealth);

        if (_currentHealth <= 0)
        {
            Die();
        }

        //damage flash effect
        _damageFlash.CallDamageFlash();
    }

    private void Die()
    {
        DestroyObject(gameObject);
    }
}