using UnityEngine;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode] // Allows execution in the Unity Editor
public class CylinderWallPlacer : MonoBehaviour
{
    public GameObject[] groundPrefabs; // Assign 3 ground prefabs in Inspector
    public int numberOfPieces = 12; // How many pieces form the circle
    public float radius = 10f; // Radius of the cylinder
    public int heightLevels = 3; // Number of vertical layers
    public float pieceHeight = 5f; // Correct height spacing
    public bool generateCylinder = false; // Toggle to generate in the editor

    void Update()
    {
        if (generateCylinder)
        {
            generateCylinder = false; // Reset toggle after generation
            GenerateCylinderWall();
        }
    }

    void GenerateCylinderWall()
    {
        // Check if groundPrefabs array is populated
        if (groundPrefabs == null || groundPrefabs.Length == 0)
        {
            Debug.LogError("Ground prefabs array is not populated.");
            return;
        }

        // Remove existing pieces before generating a new one
        foreach (Transform child in transform)
        {
#if UNITY_EDITOR
            Undo.DestroyObjectImmediate(child.gameObject);
#else
            DestroyImmediate(child.gameObject);
#endif
        }

        float angleStep = 360f / numberOfPieces; // Angle between each piece

        for (int h = 0; h < heightLevels; h++) // Loop through height levels
        {
            float verticalOffset = h * pieceHeight; // Ensure proper vertical spacing

            for (int i = 0; i < numberOfPieces; i++) // Loop around the cylinder
            {
                float angle = i * angleStep; // Current angle

                Vector3 position = new Vector3(
                    Mathf.Cos(angle * Mathf.Deg2Rad) * radius,
                    verticalOffset,  // Ensure proper height separation
                    Mathf.Sin(angle * Mathf.Deg2Rad) * radius
                );

                // Rotate toward the center and set Z rotation to 90 degrees
                Quaternion rotation = Quaternion.Euler(0, -angle, 90); // Z-rotation set to 90

                GameObject prefab = null;

                // Check if the current height level is a multiple of four
                if (h % 4 == 0)
                {
                    // Use "Road_Lane_01" prefab exclusively for this level
                    prefab = groundPrefabs.FirstOrDefault(p => p.name == "Road Lane_01");
                }
                else
                {
                    // Pick a random ground prefab excluding "Road_Lane_01"
                    prefab = groundPrefabs.Where(p => p.name != "Road Lane_01").OrderBy(p => Random.value).FirstOrDefault();
                }

                if (prefab == null)
                {
                    Debug.LogError("Prefab not found for the specified criteria.");
                    continue;
                }

                // Instantiate prefab in the Editor
#if UNITY_EDITOR
                GameObject newPiece = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                if (newPiece == null)
                {
                    Debug.LogError("Failed to instantiate prefab.");
                    continue;
                }
                Undo.RegisterCreatedObjectUndo(newPiece, "Create Cylinder Piece");
#else
                GameObject newPiece = Instantiate(prefab);
#endif
                // Set the tag of the instantiated prefab to "Obstacle"
                newPiece.tag = "Obstacle";  // Tagging the prefab as "Obstacle"

                newPiece.transform.SetPositionAndRotation(position, rotation);
                newPiece.transform.SetParent(transform);
            }
        }
    }
}
