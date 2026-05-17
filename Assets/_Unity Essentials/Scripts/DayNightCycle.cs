using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day Length Settings")]
    [Tooltip("How many real-time seconds a full in-game day takes.")]
    public float dayDurationInSeconds = 120f;

    [Header("Rotation Settings")]
    [Tooltip("Axis the light rotates around.")]
    public Vector3 rotationAxis = Vector3.right;

    private float rotationSpeed;

    void Start()
    {
        // 360 degrees divided by the total seconds in a day
        rotationSpeed = 360f / dayDurationInSeconds;
    }

    void Update()
    {
        // Rotate the light smoothly over time
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }
}
