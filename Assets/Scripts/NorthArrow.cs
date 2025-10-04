using UnityEngine;

public class NorthArrow : MonoBehaviour
{
    [SerializeField] private float rotationSmoothSpeed = 5f; // optional: smooth rotation

    void Update()
    {
        // Global up vector
        Vector2 globalUp = Vector2.up;

        // Calculate target angle in degrees
        float targetAngle = Mathf.Atan2(globalUp.y, globalUp.x) * Mathf.Rad2Deg;

        // If your sprite points right by default, no adjustment needed
        // If it points up, subtract 90 degrees:
        targetAngle -= 90f;

        // Smoothly rotate toward target
        transform.rotation = Quaternion.Lerp(transform.rotation,
                                             Quaternion.Euler(0f, 0f, targetAngle),
                                             Time.deltaTime * rotationSmoothSpeed);
    }
}
