using UnityEngine;

public class WindManager : MonoBehaviour
{
    [Header("Wind Settings")]
    [SerializeField] private float windChangeFrequency = 20f;
    [SerializeField] private float windChangeMaxDegrees = 45f;
    [SerializeField] private float windChangeTime = 2f;
    [SerializeField] private float windStrength = 1f;
    [SerializeField] private float startAngle = -1f;

    public Vector2 CurrentWind { get; private set; }

    private Vector2 targetWind;
    private float changeTimer;
    private float blendTimer;

    void Start()
    {
        // Initialize wind direction
        if (startAngle < 0)
        {
            startAngle = Random.Range(0f, 360f);
        }
        CurrentWind = new Vector2(Mathf.Cos(startAngle * Mathf.Deg2Rad), Mathf.Sin(startAngle * Mathf.Deg2Rad)) * windStrength;
        targetWind = CurrentWind;
        changeTimer = windChangeFrequency;
    }

    void Update()
    {
        changeTimer -= Time.deltaTime;

        // Trigger a new target wind direction when timer expires
        if (changeTimer <= 0f)
        {
            changeTimer = windChangeFrequency;
            PickNewWindDirection();
            blendTimer = 0f;
        }

        // Smoothly interpolate to the target direction
        if (blendTimer < windChangeTime)
        {
            blendTimer += Time.deltaTime;
            float t = Mathf.Clamp01(blendTimer / windChangeTime);
            CurrentWind = Vector2.Lerp(CurrentWind, targetWind, t);
        }
    }

    void PickNewWindDirection()
    {
        // Get current direction angle
        float currentAngle = Mathf.Atan2(CurrentWind.y, CurrentWind.x) * Mathf.Rad2Deg;

        // Add a random offset within range
        float newAngle = currentAngle + Random.Range(-windChangeMaxDegrees, windChangeMaxDegrees);

        // Calculate new wind vector
        targetWind = new Vector2(Mathf.Cos(newAngle * Mathf.Deg2Rad), Mathf.Sin(newAngle * Mathf.Deg2Rad)) * windStrength;
    }
}
