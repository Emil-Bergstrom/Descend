using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private float rotationSpeed;
    [SerializeField] private Transform player;
    [SerializeField] private Transform cameraFollow;

    private float _yaw;
    private float _pitch;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _yaw = cameraFollow.transform.eulerAngles.y;
        _pitch = cameraFollow.transform.eulerAngles.x;
    }

    private void LateUpdate()
    {
        if (GamePanels.isPaused)
        {
            return;
        }

        float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
        float vertical = Input.GetAxis("Mouse Y") * rotationSpeed;
        //Debug.Log("Horizontal: " + horizontal + " Vertical: " + vertical);
        _yaw += horizontal;
        _pitch -= vertical;
        _pitch = Mathf.Clamp(_pitch, 0, 75f); //Where you can look
 
        cameraFollow.transform.rotation = Quaternion.Euler(_pitch, _yaw, 0);

        // Set players rotation the same as cameras rotation
        Vector3 forwardDirection = new Vector3(cameraFollow.transform.forward.x, 0, cameraFollow.transform.forward.z).normalized;
        player.rotation = Quaternion.LookRotation(forwardDirection);
    }
}
