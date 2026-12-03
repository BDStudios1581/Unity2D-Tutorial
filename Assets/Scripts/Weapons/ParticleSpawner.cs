using Unity.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class ParticleSpawner : MonoBehaviour
{
    public ObjectPool<ParticlePool> _particlepool;

    private PlayerAimAndShoot _playerAimAndShoot;

    private void Start()
    {
          _playerAimAndShoot = GetComponent<PlayerAimAndShoot>();

        _particlepool = new ObjectPool<ParticlePool>(CreateParticle, OnTakeParticlesFromPool, OnReturnParticlesToPool, OnDestroyParticles, true, 1000, 1000); ;
    }

    //what to call when there are NO objects in the pool
    private ParticlePool CreateParticle()
    {
        ParticlePool particles = Instantiate(_playerAimAndShoot._particles, _playerAimAndShoot.bulletSpawnPoint.position, _playerAimAndShoot.gun.transform.rotation);

        particles.SetPool(_particlepool);

        return particles;
    }

    //what to call when you want to TAKE an object form the pool
    private void OnTakeParticlesFromPool(ParticlePool particles)
    {
        //set the transform position and rotation
        particles.transform.position = _playerAimAndShoot.bulletSpawnPoint.position;
        particles.transform.rotation = _playerAimAndShoot.gun.transform.rotation;
    }

    //what to call when you want to RETURN an object to the pool
    private void OnReturnParticlesToPool(ParticlePool particles)
    {

    }

    private void OnDestroyParticles(ParticlePool particles)
    {

    }









}