using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Transform sail;
    [SerializeField] private Transform rudder;
    [SerializeField] private WindManager wind;
    [SerializeField] private float minSpeed;

    [Header("Sail Settings")]
    [SerializeField] private float maxSailAngle = 60f; // max rotation left/right
    [SerializeField] private float sailTurnSpeed = 90f; // degrees/sec

    [Header("Rudder Settings")]
    [SerializeField] private float maxRudderAngle = 30f; // max rudder rotation
    [SerializeField] private float rudderTurnSpeed = 90f; // degrees/sec
    [SerializeField] private float shipTurnSpeed = 50f; // ship rotation speed

    private Rigidbody2D rb;
    private float rudderInput;
    private float sailInput;
    private float sailForce;
    private float sailCurrentAngle = 0f;   // current rotation relative to ship forward
    private float rudderCurrentAngle = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMoveRudder(InputValue value)
    {
        rudderInput = value.Get<float>();
    }

    public void OnMoveSail(InputValue value)
    {
        sailInput = value.Get<float>();
    }

    private void UpdateSailRotation()
    {
        if (sailInput == 0f)
        {
            return;
        }

        // Target angle based on input
        float targetAngle = sailInput * maxSailAngle;

        // Smoothly rotate sail toward target angle
        sailCurrentAngle = Mathf.MoveTowards(
            sailCurrentAngle,
            targetAngle,
            sailTurnSpeed * Time.fixedDeltaTime
        );

        // Apply rotation relative to ship forward (transform.up)
        sail.localRotation = Quaternion.Euler(0f, 0f, sailCurrentAngle);
    }

    private void UpdateRudderRotation()
    {
        float targetAngle = rudderInput * maxRudderAngle;

        rudderCurrentAngle = Mathf.MoveTowards(
            rudderCurrentAngle,
            targetAngle,
            rudderTurnSpeed * Time.fixedDeltaTime
        );

        rudder.localRotation = Quaternion.Euler(0f, 0f, rudderCurrentAngle);
    }

    private void CalcSailForce()
    {
        // Force is based on how aligned sail is with the wind
        sailForce = Vector2.Dot(sail.right.normalized, wind.CurrentWind.normalized);
        sailForce = Mathf.Max(minSpeed, sailForce); // clamp to 0+
    }

    private void Move()
    {
        // Rotate ship based on rudder and sail force
        float turnAmount = -rudderCurrentAngle * sailForce * shipTurnSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation + turnAmount);

        // Move ship forward based on sail force
        rb.linearVelocity = transform.up * sailForce * moveSpeed;
    }


    void FixedUpdate()
    {
        UpdateSailRotation();
        UpdateRudderRotation();
        CalcSailForce();
        Move();
    }
}