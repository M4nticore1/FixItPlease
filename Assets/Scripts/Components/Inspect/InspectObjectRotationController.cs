using UnityEngine;

public class InspectObjectRotationController : MonoBehaviour
{
    private Camera cam;

    [SerializeField] private SelectController selectController;

    [Header("Rotation")]
    [SerializeField] private float rotationSnappiness = 12f;
    [SerializeField] private float rotationStopSpeed = 8f;
    [SerializeField] private float stopThreshold = 0.001f;
    [SerializeField] private float rotationReturnSpeed = 6f;

    [Header("Pitch limit")]
    [SerializeField, Range(0f, 90f)] private float maxPitch = 90f;
    [SerializeField] private float returnSpeed = 8f;

    private Vector2 currentRotationPower = Vector2.zero;
    private Vector2 targetRotationPower = Vector2.zero;

    private float yaw = 0f;
    private float pitch = 0f;

    private Quaternion initialLocalRotation;
    private Quaternion baseRotation;

    private void Awake()
    {
        cam = Camera.main;

        if (cam == null) {
            Debug.LogError("Camera is not valid!");
            enabled = false;
            return;
        }

        if (selectController == null) {
            Debug.LogError("SelectController is not valid!");
        }

        initialLocalRotation = transform.localRotation;
        ResetBaseRotation();
    }

    private void OnEnable()
    {
        if (selectController != null) {
            selectController.OnDeselected += HandleDeselected;
        }
    }

    private void OnDisable()
    {
        if (selectController != null) {
            selectController.OnDeselected -= HandleDeselected;
        }
    }

    private void Update()
    {
        if (selectController != null && !selectController.IsSelected) {
            ReturnToInitialRotation();
            return;
        }

        ProcessStopRotation();
        ProcessRotation();
    }

    public void ResetBaseRotation()
    {
        baseRotation = transform.rotation;
        yaw = 0f;
        pitch = 0f;
    }

    public void SetTargetRotation(Vector2 value)
    {
        targetRotationPower = value;
    }

    public void AddTargetRotation(Vector2 value)
    {
        SetTargetRotation(targetRotationPower + value);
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

        var hasInput = currentRotationPower.sqrMagnitude > 0f;
        var needsReturn = Mathf.Abs(pitch) > maxPitch;

        if (!hasInput && !needsReturn)
            return;

        if (cam == null) {
            cam = Camera.main;
            if (cam == null)
                return;
        }

        yaw += -currentRotationPower.x * Time.deltaTime;
        pitch += currentRotationPower.y * Time.deltaTime;

        if (Mathf.Abs(pitch) > maxPitch) {
            var target = Mathf.Sign(pitch) * maxPitch;
            var returnT = 1f - Mathf.Exp(-returnSpeed * Time.deltaTime);
            pitch = Mathf.Lerp(pitch, target, returnT);

            if (Mathf.Abs(pitch - target) < 0.01f)
                pitch = target;
        }

        var camRight = cam.transform.right;
        camRight.y = 0f;
        camRight = camRight.sqrMagnitude > 0.0001f ? camRight.normalized : Vector3.right;

        var yawRot = Quaternion.AngleAxis(yaw, Vector3.up);
        var pitchRot = Quaternion.AngleAxis(pitch, camRight);

        transform.rotation = pitchRot * yawRot * baseRotation;
    }

    private void ReturnToInitialRotation()
    {
        StopImmediate();

        var t = 1f - Mathf.Exp(-rotationReturnSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, initialLocalRotation, t);

        if (Quaternion.Angle(transform.localRotation, initialLocalRotation) < 0.05f)
            transform.localRotation = initialLocalRotation;

        ResetBaseRotation();
    }

    private void HandleDeselected()
    {
        SetTargetRotation(Vector2.zero);
    }
}