using UnityEngine;

public class RotateToInput2D : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputHandler inputHandler;

    [Header("Settings")]
    [Tooltip("Set to -90 if your sprite faces UP by default, or 0 if it faces RIGHT.")]
    [SerializeField] private float angleOffset = 0f;
    [SerializeField] private float rotationSpeed = 15f;
    [SerializeField] private bool instantRotation = true;

    [Header("Rotation Limits")]
    [Tooltip("Maximum degrees allowed to rotate left or right from the starting angle.")]
    [SerializeField] private float maxAngle = 90f;

    private Camera _mainCamera;
    private float _baseAngle;

    private void Awake()
    {
        _mainCamera = Camera.main;

        // Store the initial Z rotation as the center point
        _baseAngle = transform.eulerAngles.z;

        if (inputHandler == null)
        {
            inputHandler = FindFirstObjectByType<InputHandler>();
        }
    }

    private void Update()
    {
        if (inputHandler == null || !inputHandler.TouchHeld) return;

        // 1. Read the current pointer/touch screen position
        Vector2 screenPos = inputHandler.TouchCurrentPosition;
        Vector3 worldPos = _mainCamera.ScreenToWorldPoint(screenPos);

        // 2. Calculate direction from the object to the input position
        Vector2 direction = (Vector2)worldPos - (Vector2)transform.position;
        if (direction.sqrMagnitude < 0.001f) return;

        // 3. Calculate target angle and find the shortest signed difference from the base angle
        float rawAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + angleOffset;
        float relativeAngle = Mathf.DeltaAngle(_baseAngle, rawAngle);

        // 4. Clamp the relative angle between -maxAngle and +maxAngle
        float clampedRelativeAngle = Mathf.Clamp(relativeAngle, -maxAngle, maxAngle);
        float finalAngle = _baseAngle + clampedRelativeAngle;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, finalAngle);

        // 5. Apply rotation (instant or smooth)
        if (instantRotation)
        {
            transform.rotation = targetRotation;
        }
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}
