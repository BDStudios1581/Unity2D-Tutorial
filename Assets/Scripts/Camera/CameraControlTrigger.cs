using Cinemachine;
using UnityEngine;
using UnityEditor;
using UnityEngine.TextCore.Text;


public class CameraControlTrigger : MonoBehaviour
{
    public CustomInspectorObject customInspectorObject;

    private Collider2D _coll;

    private void Start()
    {
        _coll = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            
            if (customInspectorObject.panCameraOnContact)
            {
                //pan the camera based on the pan Direction in the inspector
                CameraManager.instance.PanCameraOnContact(customInspectorObject.panDistance, customInspectorObject.panTime, customInspectorObject.panDirection, false);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Vector2 exitDirection = (collision.transform.position - _coll.bounds.center).normalized;

            if (customInspectorObject.swapCameras && customInspectorObject.cameraOnLeft != null && customInspectorObject.cameraOnRight != null)
            {
                //swap cameras
                CameraManager.instance.SwapCamera(customInspectorObject.cameraOnLeft, customInspectorObject.cameraOnRight, exitDirection);
            }

            if (customInspectorObject.panCameraOnContact)
            {
                //pan the camera back to the starting position
                CameraManager.instance.PanCameraOnContact(customInspectorObject.panDistance, customInspectorObject.panTime, customInspectorObject.panDirection, true);
            }
        }
    }
}

[System.Serializable]
public class CustomInspectorObject
{
    public bool swapCameras = false;
    public bool panCameraOnContact = false;

    [HideInInspector] public CinemachineVirtualCamera cameraOnLeft;
    [HideInInspector] public CinemachineVirtualCamera cameraOnRight;

    [HideInInspector] public PanDirection panDirection;
    [HideInInspector] public float panDistance = 3f;
    [HideInInspector] public float panTime = 0.35f;
}

public enum PanDirection
{
    Up,
    Down,
    Left,
    Right
}

[CustomEditor(typeof(CameraControlTrigger))]
public class MyScriptEditor : Editor
{
    CameraControlTrigger _cameraControlTrigger;

    private void OnEnable()
    {
        _cameraControlTrigger = (CameraControlTrigger)target;   
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (_cameraControlTrigger.customInspectorObject.swapCameras)
        {
            _cameraControlTrigger.customInspectorObject.cameraOnLeft = EditorGUILayout.ObjectField("Camera on Left", _cameraControlTrigger.customInspectorObject.cameraOnLeft, typeof(CinemachineVirtualCamera), true) as CinemachineVirtualCamera;

            _cameraControlTrigger.customInspectorObject.cameraOnRight = EditorGUILayout.ObjectField("Camera on Right", _cameraControlTrigger.customInspectorObject.cameraOnRight, typeof(CinemachineVirtualCamera), true) as CinemachineVirtualCamera;
        }

        if (_cameraControlTrigger.customInspectorObject.panCameraOnContact)
        {
            _cameraControlTrigger.customInspectorObject.panDirection = (PanDirection)EditorGUILayout.EnumPopup("Camera Pan Direction",
                _cameraControlTrigger.customInspectorObject.panDirection);

            _cameraControlTrigger.customInspectorObject.panDistance = EditorGUILayout.FloatField("Pan Distance", _cameraControlTrigger.customInspectorObject.panDistance);
            _cameraControlTrigger.customInspectorObject.panTime = EditorGUILayout.FloatField("Pan Time", _cameraControlTrigger.customInspectorObject.panTime);
        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(_cameraControlTrigger);
        }
    }
}