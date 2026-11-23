using System;
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _bulletprefab;
    [SerializeField] private float _bulletSpeed = 15f;
    [SerializeField] private float _timeBtwAttacks = 2f;

    private float _shootTimer;

    private Rigidbody2D _bulletRB;

    private EnemyProjectile _enemyProjectile;

    private Collider2D _coll;

    private void Start()
    {
        _coll = GetComponent<Collider2D>();
    }

    private void Update()
    {
        //update Timer
        _shootTimer += Time.deltaTime;

        if (_shootTimer >= _timeBtwAttacks)
        {
            //reset timer
            _shootTimer = 0;

            //shootProjectile
            Shoot();
        }
    }

    private void Shoot()
    {
        //spawn a bullet 
       _bulletRB =   Instantiate(_bulletprefab, transform.position, transform.rotation);

        //set bullet's facing direction
        _bulletRB.transform.right = GetShootDirection();

        //set the bullet's velocity
        _bulletRB.linearVelocity = _bulletRB.transform.right * _bulletSpeed;

        //grab a refference to enemyProjectile
        _enemyProjectile = _bulletRB.gameObject.GetComponent<EnemyProjectile>();

        //set enemyColl
        _enemyProjectile._enemyColl = _coll;
    }

    public  Vector2 GetShootDirection()
    {
        Transform _playerTrans = GameObject.FindGameObjectWithTag("Player").transform;

        return (_playerTrans.position - transform.position).normalized;
    }
}