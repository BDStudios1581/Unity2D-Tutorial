using System.Collections;
using UnityEngine;

public class SafeGroundSaver : MonoBehaviour
{
    [SerializeField] private float saveFrequency = 3f;

    public Vector2 SafeGroundLocation { get; private set; } = Vector2.zero;

    private Coroutine safeGroundCoroutine;

    private GroundCheck groundCheck;

    private void Start()
    {
        groundCheck = GetComponent<GroundCheck>();

        safeGroundCoroutine = StartCoroutine(SaveGroundLocation());

        //initialize a starting safe positiion
        SafeGroundLocation = transform.position;
    }

    private IEnumerator SaveGroundLocation()
    {
        //update timer
        float elapsedTime = 0f;
        while (elapsedTime < saveFrequency)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        //if player is touching ground
        //update SafeGroundLocation
        if (groundCheck.IsGrounded())
        {
            SafeGroundLocation = transform.position;
        }

        SafeGroundLocation = transform.position;

        //restart the coroutine
        safeGroundCoroutine = StartCoroutine(SaveGroundLocation());
    }

    public void WarpPlayerToSafeGround()
    {
        transform.position = SafeGroundLocation;
    }

}
