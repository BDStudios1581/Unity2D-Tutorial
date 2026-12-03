 using UnityEngine;

public class TrajectoryLine : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private PlayerAimAndShoot _playerAimAndShoot;
	[SerializeField] private Transform _bulletSpawnPoint;

	[Header("Trajectory Line Smoothness/Lenght")]
	[SerializeField] private int _segmentCount = 50;
	[SerializeField] private float _curveLength = 3.5f;

	private Vector2[] _segments;
	private LineRenderer _lineRenderer;

	private Bullet _bullet;

	private float _projectileSpeed;
	private float _projectileGravityFromRB;

	private const float TIME_CURVE_ADDITION = 0.5f;


	private void Start()
    {
		//intitalize segements
		_segments = new Vector2[_segmentCount];

		// grab line renderer component and see it's number of points
		_lineRenderer = GetComponent<LineRenderer>();
		_lineRenderer.positionCount = _segmentCount;

		// grab the projectile speed from the player's bullet behaviour
		_bullet = _playerAimAndShoot.bullet;
		_projectileSpeed = _bullet._physicsBulletSpeed;
		_projectileGravityFromRB = _bullet._physicsBulletGravity;
	}

    private void Update()
    {
		//set the starting position of the line renderer
		Vector2 startPos = _bulletSpawnPoint.position;
		_segments[0] = startPos;
		_lineRenderer.SetPosition(0, startPos);

		//set the starting velocity based on the bullet physics
		Vector2 startVelocity = transform.right * _projectileSpeed;

		for (int i = 0; i < _segmentCount; i++)
		{
			//compute the time offset assuming we're using a RB for physics
			float timeOffset = (i * Time.fixedDeltaTime * _curveLength);

			//compute the gravity offset assuming we're using a RB
			Vector2 gravityOffset = TIME_CURVE_ADDITION * Physics2D.gravity * _projectileGravityFromRB * Mathf.Pow(timeOffset, 2);

			//set the position of the point in the line renderer
			_segments[i] = _segments[0] + startVelocity * timeOffset + gravityOffset;
			_lineRenderer.SetPosition(i, _segments[i]);
		}
    }

}