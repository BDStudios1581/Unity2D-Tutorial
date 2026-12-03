using System;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore;

//Direction = Origin - Destination

public class PlayerAimAndShoot : MonoBehaviour
{
     public GameObject gun;
     public Bullet bullet;
     public Transform bulletSpawnPoint;
    public ParticlePool _particles;

    private GameObject bulletInst;
    private ParticleSystem _ShootParticlesInst;

    private Vector2 worldPosition;
    private Vector2 direction;
    private float angle;

    private BulletSpawner _bulletspawner;
    private ParticleSpawner _particleSpawner;

    private void Start()
    {
        _bulletspawner = GetComponent<BulletSpawner>();
        _particleSpawner = GetComponent<ParticleSpawner>();
    }

    private void Update()
    {
        HeandleGunRotation();
        HandleGunShooting();
    }


    private void HeandleGunRotation()
    {
        //rotate the gun towards the mouse position
        worldPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        direction = (worldPosition - (Vector2)gun.transform.position).normalized;
        gun.transform.right = direction;


        //flip the gun when it reaches a 90 degree threshold
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Vector3 localScale = new Vector3(1f, 1f, 1f);
        if (angle > 90 || angle < -90)
        {
            localScale.y = -1f;
        }
        else
        {
            localScale.y = 1f;
        }

        gun.transform.localScale = localScale;
    }
    private void HandleGunShooting()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {

            //sapwn bullet
            // bulletInst = Instantiate(bullet, bulletSpawnPoint.position, gun.transform.rotation);
            _bulletspawner._pool.Get();

            //spawn particles
            //_ShootParticlesInst = Instantiate(_particles, bulletSpawnPoint.position, gun.transform.rotation);
            _particleSpawner._particlepool.Get();
        }
    }
}