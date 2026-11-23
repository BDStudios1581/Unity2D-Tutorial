using UnityEngine;

public class EnemyProjectile : MonoBehaviour,IDeflectable
{
    private IDamageable _iDamageable;
    [SerializeField] private float _damageAmount = 1f;
    [SerializeField] private AnimationCurve _speedCurve;

    public Collider2D _enemyColl { get; set; }
    [field: SerializeField] public float ReturnSpeed { get; set; } = 15f;
    public bool IsDeflecting { get; set; }

    private Collider2D _coll;

    private Rigidbody2D _rb;

    private float _speed,_time;

    private void Start()
    {
        _coll = GetComponent<Collider2D>();
        _rb = GetComponent<Rigidbody2D>();

        IgnoreCollisionWithEnemyToggle();
    }

    private void FixedUpdate()
    {
        if (IsDeflecting)
        {
            _speed = _speedCurve.Evaluate(_time);
            _time += Time.fixedDeltaTime;

            _rb.linearVelocity = transform.right * _speed * ReturnSpeed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        _iDamageable = collision.GetComponent<IDamageable>();
        if (_iDamageable != null)
        {
            //damage
            _iDamageable.Damage(_damageAmount);
        }
    }

    private void IgnoreCollisionWithEnemyToggle()
    {
        if (!Physics2D.GetIgnoreCollision(_coll,_enemyColl))
        {
            //turn ON ignore collisions
            Physics2D.IgnoreCollision(_coll,_enemyColl,true);
        }
        else
        {
            //turn OFF ignore collisions
            Physics2D.IgnoreCollision(_coll, _enemyColl, false);
        }
    }

    public void Deflect(Vector2 direction)
    {
        //toogle IsDeflecting
        IsDeflecting = true;

        //make it so you CAN damage the enemy
        IgnoreCollisionWithEnemyToggle();

        //if the hitDirection is LEFT and the current bullet travel direction is RIGHT || if the hitDirection is RIGHT and the current bullet direction is LEFT
        if ((direction.x > 0 && transform.right.x < 0) || (direction.x < 0 && transform.right.x > 0))
        {
            transform.right = -transform.right;
        }


        _rb.linearVelocity = transform.right * ReturnSpeed;
    }
}