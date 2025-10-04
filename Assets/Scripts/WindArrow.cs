using UnityEngine;

public class WindArrow : MonoBehaviour
{
    [SerializeField] private WindManager windManager; // assign in Inspector
    [SerializeField] private float rotationSmoothTime = 5f; // higher = snappier rotation

    void Update()
    {
        if (windManager == null) return;

        Vector2 wind = windManager.CurrentWind;
        if (wind.sqrMagnitude < 0.0001f) return; // ignore zero wind

        // Calculate angle in degrees (Z rotation)
        float targetAngle = Mathf.Atan2(wind.y, wind.x) * Mathf.Rad2Deg;

        // Smoothly rotate towards the target angle
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSmoothTime);
    }
}
