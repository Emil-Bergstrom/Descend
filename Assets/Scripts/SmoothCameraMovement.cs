using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SmoothCameraMovement : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime;
    [SerializeField] private float rotationSpeed;

    private Vector3 _offset;
    private Vector3 _currentVelocity = Vector3.zero;

    private float _yaw;
    private float _pitch;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _offset = transform.position - target.position;
        _yaw = transform.eulerAngles.y;
        _pitch = transform.eulerAngles.x;

    }

    // Update is called once per frame
    void LateUpdate()
    {
        float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
        float vertical = Input.GetAxis("Mouse Y") * rotationSpeed;

        _yaw += horizontal;
        _pitch += vertical;
        _pitch = Mathf.Clamp(_pitch, -89f, 0); //Where you can look

        Vector3 offset = new Vector3(0, 0, _offset.magnitude);
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
        Vector3 desiredPosition = target.position + rotation * offset;

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _currentVelocity, smoothTime);
        transform.LookAt(target);

        Vector3 forwardDirection = new Vector3(transform.forward.x, 0, transform.forward.z).normalized;
        target.rotation = Quaternion.LookRotation(forwardDirection);
    }
}