using System.Collections.Generic;
using UnityEngine;

public class SpinningObstacles : MonoBehaviour
{
    [SerializeField] private List<GameObject> obstacles = new List<GameObject>();
    [SerializeField] private float radius;
    [SerializeField] private float speed;
    private float allMaxFallSpeed;
    [SerializeField] private float xRotation = 90f; // New field to specify the x-rotation

    private float angleOffset;
    private float currentAngle = 0f;

    // Start is called before the first frame update
    void Start()
    {
        angleOffset = 360f / obstacles.Count;

        allMaxFallSpeed = speed;
        bool isEasyMode = PlayerPrefs.GetInt("EasyMode", 1) == 1;
        SetEasyMode(isEasyMode);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 center = CalculateCenter();

        currentAngle += speed * Time.deltaTime * 25f;
        for (int current = 0; current < obstacles.Count; current++)
        {
            float angle = currentAngle + (current * angleOffset);
            float radian = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(radian) * radius + center.x;
            float z = Mathf.Sin(radian) * radius + center.z;

            Vector3 newPos = new Vector3(x, obstacles[current].transform.position.y, z);
            obstacles[current].transform.position = newPos;

            Vector3 direction = center - obstacles[current].transform.position;
            Quaternion lookRotation = Quaternion.LookRotation(direction, Vector3.up);

            // Apply the customizable x-rotation
            obstacles[current].transform.rotation = lookRotation * Quaternion.Euler(xRotation, 0, 0);
        }
    }

    private Vector3 CalculateCenter()
    {
        Vector3 sum = Vector3.zero;
        int count = 0;

        foreach (var obj in obstacles)
        {
            if (obj != null)
            {
                sum += obj.transform.position;
                count++;
            }
        }

        return count > 0 ? sum / count : Vector3.zero; // Average position (center)
    }

    public void SetEasyMode(bool isEasyMode)
    {
        speed = isEasyMode ? allMaxFallSpeed * (3.0f / 5.0f) : allMaxFallSpeed;
    }
}

