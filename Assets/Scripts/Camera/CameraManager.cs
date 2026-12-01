using Cinemachine;
using System.Collections;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager instance;

    [SerializeField] private CinemachineVirtualCamera[] _allVirtualCameras;

    [Header("Controls for lerping the Y Damping during player Jump/fall")]
    [SerializeField] private float _fallDamAmount = 0.25f;
    [SerializeField] private float _fallDamTime = 0.35f;
    public float _fallSpeedYDampingChangeThreshold = -15f;

    public bool IsLerpingYDamping { get; private set; }
    public bool LerpedFromPlayerFalling { get; set; }

    private Coroutine _lerpYDamCoroutine;

    private CinemachineVirtualCamera _currentCamera;
    private CinemachineFramingTransposer _framingTransposer;

    private float _normYPanAmount;

    private Vector2 _startingTrackedObjectOffset;

    private float _normYDamAmount;

    private Coroutine _panCamreaCoroutine;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        for (int i = 0; i < _allVirtualCameras.Length; i++)
        {
            //set the current active camera
            _currentCamera = _allVirtualCameras[i];

            //set the framing transposer
            _framingTransposer = _currentCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
        }

        //set the YDamping amount so its based on the inspector value
        _normYDamAmount = _framingTransposer.m_YDamping;

        //set the starting position of the tracked object offset
        _startingTrackedObjectOffset = _framingTransposer.m_TrackedObjectOffset;

    
    }

    #region Lerp the Y Damping 

    public void LerpYDamping(bool isPlayerFalling)
    {
        _lerpYDamCoroutine = StartCoroutine(LerpYAction(isPlayerFalling));
    }

    public IEnumerator LerpYAction(bool isPlayerFalling)
    {
        IsLerpingYDamping = true;

        //grab the starting damping  amount
        float startDamAmount = _framingTransposer.m_YDamping;
        float endDamAmount = 0f;

        //determine the end damping amount
        if (isPlayerFalling)
        {
            endDamAmount = _fallDamAmount;
            LerpedFromPlayerFalling = true;
        }
        else
        {
            endDamAmount = _normYDamAmount;
        }

        //lerp the Dam amount
        float elapsedTime = 0f;
        while(elapsedTime < _fallDamTime)
        {
            elapsedTime += Time.deltaTime;

            float lerpedAmount = Mathf.Lerp(startDamAmount, endDamAmount, (elapsedTime / _fallDamTime));
            _framingTransposer.m_YDamping = lerpedAmount;

            yield return null;
        }


        IsLerpingYDamping = false;
    }

    #endregion

    #region Pan Camera
    
    public void PanCameraOnContact(float panDistance,float panTime, PanDirection panDirection,bool panToStartingPos)
    {
        _panCamreaCoroutine = StartCoroutine(PanCamera(panDistance, panTime, panDirection, panToStartingPos));
    }

    private IEnumerator PanCamera(float panDistance , float panTime, PanDirection panDirection , bool pantoStartingPos)
    {
        Vector2 endPos = Vector2.zero;
        Vector2 startingPos = Vector2.zero;

        //handle pan from triger
        if (!pantoStartingPos)
        {
            //set the direction and distance
            switch (panDirection)
            {
                case PanDirection.Up:
                    endPos = Vector2.up;
                    break;
                case PanDirection.Down:
                    endPos = Vector2.down;
                    break;
                case PanDirection.Left:
                    endPos = Vector2.left;
                    break;
                case PanDirection.Right:
                    endPos = Vector2.right;
                    break;
                default:
                    break;
            }

            endPos *= panDistance;

            startingPos = _startingTrackedObjectOffset;

            endPos += startingPos;

        }

        //handle  the pan back to starting position
        else
        {
            startingPos = _framingTransposer.m_TrackedObjectOffset;
            endPos = _startingTrackedObjectOffset;
        }

        //handle the actual paning of the camera
        float elapsedTime = 0f;

        while (elapsedTime < panTime)
        {
            elapsedTime += Time.deltaTime;

            Vector3 panLerp = Vector3.Lerp(startingPos, endPos, (elapsedTime / panTime));
            _framingTransposer.m_TrackedObjectOffset = panLerp;

            yield return null;
        }
    }

    #endregion

    #region Swap Cameras

    public void  SwapCamera(CinemachineVirtualCamera cameraFromLeft,CinemachineVirtualCamera cameraFromRight, Vector2 triggerExitDirection)
    {
        //if the current camera is the camera on the left  and our exit direction was  on the right 
        if (_currentCamera == cameraFromLeft && triggerExitDirection.x > 0f)
        {
            //activate the new Camera
            cameraFromRight.enabled = true;

            Debug.Log(cameraFromRight + "Enabled");

            //deactivate  the old Camera
            cameraFromLeft.enabled = false;
            Debug.Log(cameraFromLeft + "Disabled");

            //set the new camera as the current camera
            _currentCamera = cameraFromRight;

            //update our composer variable
            _framingTransposer = _currentCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
        }

        // if the current camera is the camera on the right and our trigger hit direction was on the left
        else if (_currentCamera == cameraFromRight && triggerExitDirection.x < 0f)
        {
            //activate the new Camera
            cameraFromLeft.enabled = true;
            Debug.Log(cameraFromLeft + "enabled");

            //deactivate  the old Camera
            cameraFromRight.enabled = false;
            Debug.Log(cameraFromLeft + "disabled");

            //set the new camera as the current camera
            _currentCamera = cameraFromLeft;

            //update our composer variable
            _framingTransposer = _currentCamera.GetCinemachineComponent<CinemachineFramingTransposer>();

        }
    }
    #endregion
}