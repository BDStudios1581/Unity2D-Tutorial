using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Transform attackTransform;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float damageAmount = 1f;
    [SerializeField] private LayerMask attackableLayer;
    [SerializeField] private float timeBtwAttack = 0.15f;

    public bool ShouldBeDamaging { get; private set; } = false;

    private List<IDamageable> _iDamageables = new List<IDamageable>();
    private List<IDeflectable> _iDeflectables = new List<IDeflectable>();

    private RaycastHit2D[] hits;

    private Animator anim;

    private float attackTimeCounter;

    private void Start()
    {
        anim = GetComponent<Animator>();

        //allows you to attack Right AWAY
        attackTimeCounter = timeBtwAttack;
    }

    private void Update()
    {
        if (InputManager.instance.AttackInput && attackTimeCounter >= timeBtwAttack)
        {
            //reset the Counter
            attackTimeCounter = 0;

            StartCoroutine(DamageWhileSlashActive());
            anim.SetTrigger("attack");
        }

        attackTimeCounter += Time.deltaTime;
    }
    /*
    private void Attack()
    {
        hits = Physics2D.CircleCastAll(attackTransform.position, attackRange, transform.right, 0f, attackableLayer);
 
        for (int i = 0; i < hits.Length; i++)
        {
            IDamageable iDamageable = hits[i].collider.gameObject.GetComponent<IDamageable>();

            //if we found an iDamageable
            if (iDamageable != null)
            {
                //apply damage
                iDamageable.Damage(damageAmount);
            }
        }
    }
    */

    public IEnumerator DamageWhileSlashActive()
    {
        ShouldBeDamaging = true;

        while (ShouldBeDamaging)
        {

            hits = Physics2D.CircleCastAll(attackTransform.position, attackRange, transform.right, 0f, attackableLayer);

            for (int i = 0; i < hits.Length; i++)
            {
                IDamageable iDamageable = hits[i].collider.gameObject.GetComponent<IDamageable>();

                //if we found an iDamageable
                if (iDamageable != null && !_iDamageables.Contains(iDamageable))
                {
                    //apply damage
                    iDamageable.Damage(damageAmount);
                    _iDamageables.Add(iDamageable);

                }
                //DEFLECT -----------------------------------------
                IDeflectable _iDeflectable = hits[i].collider.gameObject.GetComponent<IDeflectable>();

                if (_iDeflectable != null & !_iDeflectables.Contains(_iDeflectable))
                {
                    _iDeflectable.Deflect(transform.right);
                    _iDeflectables.Add(_iDeflectable);
                }
            }

            // Checking every single frame , Total here 3 frames
            yield return null; 

        }
        ReturnToDamageableAndDelfectable();
    }

    private void ReturnToDamageableAndDelfectable()
    {

        _iDamageables.Clear();
        _iDeflectables.Clear();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackTransform.position, attackRange);
    }

    #region Animation Triggers

    public void ShouldBeDamagingToTrue()
    {
        ShouldBeDamaging = true;
    }

    public void ShouldBeDamagingToFalse()
    {
        ShouldBeDamaging = false;
    }

    #endregion

}