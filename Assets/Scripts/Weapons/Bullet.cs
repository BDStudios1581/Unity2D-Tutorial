using System;
using System.Collections;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    [Header("General Bullet Stats")]
    [SerializeField] private LayerMask _whatDestroysBullet;
    [SerializeField] private float _destroyTime = 3f;

    [Header("Normal Bullet Stats")]
    [SerializeField] private float _normalbulletSpeed = 15f;
    [SerializeField] private float _normalBulletDamage = 1f;

    [Header("Physics Bullet Stats")]
    [SerializeField] private float _physicsBulletSpeed = 17.5f;
    [SerializeField] private float _physicsBulletGravity = 3f;
    [SerializeField] private float _physicsBulletDamage = 2f;

    private ObjectPool<Bullet> _pool;

    private Rigidbody2D _rb;

    private Coroutine _Destroybulletaftercoroutine;

    public enum BulletType
    {
        Normal,
        Physics
    }
    public BulletType _bulletType;
    private float _damage;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        // SetDestroyTime();
        _Destroybulletaftercoroutine = StartCoroutine(DeactivateBulletAfterTime());

        //change RB stats based on bullet type
        SetRBStats();


    }

    private void OnEnable()
    {
        _Destroybulletaftercoroutine = StartCoroutine(DeactivateBulletAfterTime());
        //set velocity based on bullet type
        InitializeBulletStats();

    }


    private void FixedUpdate()
    {
        if (_bulletType == BulletType.Physics)
        {
            //rotate bullet in direction of velocity
            transform.right = _rb.linearVelocity;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // is the collision within the whatDestroyBullet layerMask
        if ((_whatDestroysBullet.value & (1 << collision.gameObject.layer))>0)
        {
            //spawn particles 

            //play sound FX 

            //ScreenShake

            //Damage Enemy
            IDamageable _iDamageable = collision.gameObject.GetComponent<IDamageable>();
            if (_iDamageable != null)
            {
                //damage enemy
                _iDamageable.Damage(_damage);
            }

            //Destroy the bullet
            //Destroy(gameObject);
            _pool.Release(this);

        }
    }

    private void SetDestroyTime()
    {
        Destroy(gameObject, _destroyTime);
    }

    public void SetPool(ObjectPool<Bullet> pool)
    {
        _pool  = pool;
    }

    private IEnumerator DeactivateBulletAfterTime()
    {
        float elapsedTime = 0f;
        while (elapsedTime< _destroyTime)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        //after the timer is over 
        _pool.Release(this);
    }

    #region SetBUlletStats
    private void SetRBStats()
    {
        if (_bulletType == BulletType.Normal)
        {
            _rb.gravityScale = 0f;
        }
        else if (_bulletType == BulletType.Physics)
        {
            _rb.gravityScale = _physicsBulletGravity;
        }
    }

    private void InitializeBulletStats()
    {
        if (_bulletType == BulletType.Normal)
        {
            SetStraightVelocity();
            _damage = _normalBulletDamage;
        }
        else if (_bulletType == BulletType.Physics)
        {
            SetPhyicsVelocity();
            _damage = _physicsBulletDamage;
        }
    }

    private void SetPhyicsVelocity()
    {
        _rb.linearVelocity = transform.right * _physicsBulletSpeed;
    }


    private void SetStraightVelocity()
    {
        _rb.linearVelocity = transform.right * _normalbulletSpeed;
    }
    #endregion
}