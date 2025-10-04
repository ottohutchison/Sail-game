using UnityEngine;

public class GoalArrow2D : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;   // the player or camera
    [SerializeField] public Transform goal;     // world target
    [SerializeField] private Canvas canvas;      // UI Canvas
    [SerializeField] private float edgeBuffer = 50f; // pixels from screen edge

    private RectTransform arrowRect;
    private Camera mainCam;

    void Awake()
    {
        arrowRect = GetComponent<RectTransform>();
        mainCam = Camera.main;

        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();

        // Find the goal dynamically
        if (goal == null)
            goal = GameObject.FindWithTag("Goal")?.transform;
    }


    void Update()
    {
        if (!player || !goal) return;

        // Direction from player to goal
        Vector2 dir = (goal.position - player.position).normalized;

        // Goal position in screen space
        Vector3 screenPos = mainCam.WorldToScreenPoint(goal.position);

        // Check if goal is off-screen
        bool offScreen = screenPos.x < 0 || screenPos.x > Screen.width || screenPos.y < 0 || screenPos.y > Screen.height;

        if (offScreen)
        {
            // Arrow should be visible
            arrowRect.gameObject.SetActive(true);

            // Find screen center
            Vector2 screenCenter = new Vector2(Screen.width, Screen.height) / 2f;
            Vector2 fromCenter = (Vector2)screenPos - screenCenter;

            // Clamp to screen rectangle with edge buffer
            float angle = Mathf.Atan2(fromCenter.y, fromCenter.x);
            Vector2 clampedPos = screenCenter + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) *
                                  (Mathf.Min(screenCenter.x, screenCenter.y) - edgeBuffer);

            // Convert to canvas local position
            Vector2 canvasPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, clampedPos,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : mainCam, out canvasPos);
            arrowRect.localPosition = canvasPos;

            // Rotate arrow to point toward goal
            float arrowAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            arrowRect.rotation = Quaternion.Euler(0f, 0f, arrowAngle - 90f); // adjust if arrow points up
        }
        else
        {
            // Hide arrow if goal is on-screen
            arrowRect.gameObject.SetActive(false);
        }
    }
}
