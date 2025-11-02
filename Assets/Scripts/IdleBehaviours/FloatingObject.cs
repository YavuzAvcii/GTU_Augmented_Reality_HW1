using UnityEngine;

public class FloatMotion : MonoBehaviour
{
    [SerializeField] float floatAmplitude = 0.1f;   // height of the float (in meters)
    [SerializeField] float floatSpeed = 2f;         // how fast it moves up and down
    float startY;

    void Start()
    {
        // Record the original starting height
        startY = transform.position.y;
    }

    void Update()
    {
        // Calculate new Y position using sine wave
        float newY = startY + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;

        // Apply smooth vertical motion
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}