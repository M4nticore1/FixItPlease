using UnityEngine;

public class ApplianceRotationController : MonoBehaviour
{
    private Camera cam;

    [Header("Rotation")]
    [SerializeField] private float rotationSnappiness = 12f;
    [SerializeField] private float rotationStopSpeed = 8f;
    [SerializeField] private float stopThreshold = 0.001f;

    private Vector2 currentRotationPower;
    private Vector2 targetRotationPower;

    private void Awake()
    {
        cam = Camera.main;

        if (cam == null) {
            Debug.LogError("Camera is not valid!");
            enabled = false;
            return;
        }
    }

    private void Update()
    {
        ProcessStopRotation();
        ProcessRotation();
    }

    public void AddRotation(Vector2 value)
    {
        targetRotationPower += value;
    }

    public void StopImmediate()
    {
        targetRotationPower = Vector2.zero;
        currentRotationPower = Vector2.zero;
    }

    private void ProcessStopRotation()
    {
        var stopT = 1f - Mathf.Exp(-rotationStopSpeed * Time.deltaTime);
        targetRotationPower = Vector2.Lerp(targetRotationPower, Vector2.zero, stopT);

        if (targetRotationPower.sqrMagnitude <= stopThreshold * stopThreshold && currentRotationPower.sqrMagnitude <= stopThreshold * stopThreshold) {
            targetRotationPower = Vector2.zero;
            currentRotationPower = Vector2.zero;
        }
    }

    private void ProcessRotation()
    {
        var snapT = 1f - Mathf.Exp(-rotationSnappiness * Time.deltaTime);
        currentRotationPower = Vector2.Lerp(currentRotationPower, targetRotationPower, snapT);

        if (currentRotationPower.sqrMagnitude <= 0f)
            return;

        if (cam == null) {
            cam = Camera.main;
            if (cam == null)
                return;
        }

        var yawDelta = -currentRotationPower.x * Time.deltaTime;
        var pitchDelta = currentRotationPower.y * Time.deltaTime;

        var camRight = cam.transform.right;
        camRight.y = 0f;
        camRight = camRight.sqrMagnitude > 0.0001f ? camRight.normalized : Vector3.right;

        var yawRot = Quaternion.AngleAxis(yawDelta, Vector3.up);
        var pitchRot = Quaternion.AngleAxis(pitchDelta, camRight);

        transform.rotation = pitchRot * yawRot * transform.rotation;
    }

    private static float NormalizeAngle(float angle)
    {
        angle %= 360f;

        if (angle > 180f) {
            angle -= 360f;
        }

        return angle;
    }
}