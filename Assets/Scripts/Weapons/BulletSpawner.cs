using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

public class BulletSpawner : MonoBehaviour
{
    public ObjectPool<Bullet> _pool;

    private PlayerAimAndShoot _playerAimandShoot;

    private void Start()
    {

        _playerAimandShoot = GetComponent<PlayerAimAndShoot>();

        _pool = new ObjectPool<Bullet>(CreateBullet, OnTakeBulletfromPool, OnReturnBulletToPool, OnDestroyBullet, true, 1000, 1000); ;
    }


    private Bullet CreateBullet()
    {
        //spawn the instance of the bullet
        Bullet bullet = Instantiate(_playerAimandShoot.bullet, _playerAimandShoot.bulletSpawnPoint.position, _playerAimandShoot.gun.transform.rotation);

        //assign the bullet's pool
        bullet.SetPool(_pool);

        return bullet;
    }

    //what do we want to do when we take an object from our object pool
    private void OnTakeBulletfromPool(Bullet bullet)
    {
        //set the transform and rotation
        bullet.transform.position = _playerAimandShoot.bulletSpawnPoint.position;
        bullet.transform.right = _playerAimandShoot.gun.transform.right;

        //activate 
        bullet.gameObject.SetActive(true);
    }

    //what do we want to do when we return an object to the object pool
    private void OnReturnBulletToPool(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }

    //what do we want to do when we want to destroy an object istead of returning it to the pool
    private void OnDestroyBullet(Bullet bullet)
    {
        Destroy(bullet.gameObject);
    }
}