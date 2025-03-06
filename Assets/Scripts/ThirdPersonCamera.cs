using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] public float rotationSpeed;
    [SerializeField] private Transform player;
    [SerializeField] private Transform cameraFollow;
    [SerializeField] private CinemachineVirtualCamera cinemachineCamera;
    public bool isRagdoll = false;

    public float normalFOV = 60f; // Default FOV
    public float zoomedFOV = 70f; // FOV when holding Space
    public float fovSpeed = 5f;   // Speed of transition

    private float _yaw;
    private float _pitch;

    void Start()
    {
       
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _yaw = cameraFollow.transform.eulerAngles.y;
        _pitch = cameraFollow.transform.eulerAngles.x;

        // Increase the field of view of the camera
        if (cinemachineCamera == null)
            cinemachineCamera = GetComponent<CinemachineVirtualCamera>();

        cinemachineCamera.m_Lens.FieldOfView = normalFOV; // Set initial FOV
    }

    void Update()
    {
        if (isRagdoll)
        {
            rotationSpeed = 0;
        }
        float targetFOV = Input.GetKey(KeyCode.Space) ? zoomedFOV : normalFOV;
        cinemachineCamera.m_Lens.FieldOfView = Mathf.Lerp(cinemachineCamera.m_Lens.FieldOfView, targetFOV, Time.deltaTime * fovSpeed);
    }

    private void LateUpdate()
    {
        if (GamePanels.isPaused)
        {
            return;
        }

        float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
        float vertical = Input.GetAxis("Mouse Y") * rotationSpeed;
     
        _yaw += horizontal;
        _pitch -= vertical;
        _pitch = Mathf.Clamp(_pitch, 0, 60f); //Where you can look
 
        cameraFollow.transform.rotation = Quaternion.Euler(_pitch, _yaw, 0);

        // Set players rotation the same as cameras rotation
        Vector3 forwardDirection = new Vector3(cameraFollow.transform.forward.x, 0, cameraFollow.transform.forward.z).normalized;
        player.rotation = Quaternion.LookRotation(forwardDirection);
    }
}
