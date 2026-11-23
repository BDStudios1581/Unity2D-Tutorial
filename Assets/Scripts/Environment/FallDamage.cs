using UnityEngine;

public class FallDamage : MonoBehaviour
{
    private PlayerHealth playerHealth;
    // private SafeGroundSaver safeGroundSaver;
    private SafeGroundCheckPointSaver safeGroundCheckPointSaver;

    private void Start()
    {
        safeGroundCheckPointSaver = GameObject.FindGameObjectWithTag("Player").GetComponent<SafeGroundCheckPointSaver>();
        // safeGroundSaver = GameObject.FindGameObjectWithTag("Player").GetComponent<SafeGroundSaver>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

            //damage the player
            playerHealth.Damage(1f);

            //warp the player to the SafeGroundLocation
            // safeGroundSaver.WarpPlayerToSafeGround();
            safeGroundCheckPointSaver.WarpPlayerToSafeGround();
        }
    }
}