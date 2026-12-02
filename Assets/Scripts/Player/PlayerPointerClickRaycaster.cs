using System;
using UnityEngine;
using UnityEngine.InputSystem;

public struct ClickData
{
    public Collider collider;
}

public class PlayerPointerClickRaycaster : MonoBehaviour
{
    private static PlayerPointerClickRaycaster instance;
    public static PlayerPointerClickRaycaster Instance => instance ??= FindFirstObjectByType<PlayerPointerClickRaycaster>();

    [SerializeField] private Camera cam;
    [SerializeField] private PlayerInputHandler inputHandler;

    [Header("Params")]
    [SerializeField] private float maxDistance = 100f;
    [SerializeField] private LayerMask layerMask = ~0;

    [Range(0f, 1f)]
    [SerializeField] private float maxMoveThresholdPercent = 0.01f;

    public event Action<ClickData> OnClicked;

    private Vector2 pressScreenPosition;
    private bool hasPressPosition;

    private void Awake()
    {
        if (instance != null && instance != this) {
            Debug.LogError("Instance is not null!");
            enabled = false;
            return;
        }

        if (cam == null) {
            Debug.LogError("cam is not valid!");
            enabled = false;
            return;
        }

        if (inputHandler == null) {
            Debug.LogError("inputHandler is not valid!");
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        if (inputHandler != null) {
            inputHandler.InteractIA.started += HandlePointerDown;
            inputHandler.InteractIA.canceled += HandlePointerUp;
        }
    }

    private void OnDisable()
    {
        if (inputHandler != null) {
            inputHandler.InteractIA.started -= HandlePointerDown;
            inputHandler.InteractIA.canceled -= HandlePointerUp;
        }
    }

    private void HandlePointerDown(InputAction.CallbackContext ctx)
    {
        if (Pointer.current == null) {
            hasPressPosition = false;
            return;
        }

        pressScreenPosition = Pointer.current.position.ReadValue();
        hasPressPosition = true;
    }

    public void HandlePointerUp(InputAction.CallbackContext ctx)
    {
        if (!hasPressPosition || Pointer.current == null) {
            hasPressPosition = false;
            return;
        }

        var releaseScreenPosition = Pointer.current.position.ReadValue();
        hasPressPosition = false;

        if (IsPointerMovedBeyondThreshold(pressScreenPosition, releaseScreenPosition)) {
            return;
        }

        var ray = cam.ScreenPointToRay(releaseScreenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, layerMask, QueryTriggerInteraction.Ignore)) {
            if (hit.collider.TryGetComponent<IClickable>(out var clickable)) {
                clickable.Click();
            }
        }

        ClickData clickData = new()
        {
            collider = hit.collider
        };

        OnClicked?.Invoke(clickData);
    }

    private bool IsPointerMovedBeyondThreshold(Vector2 startPos, Vector2 endPos)
    {
        if (maxMoveThresholdPercent <= 0f) {
            return false;
        }

        var width = Mathf.Max(1f, Screen.width);
        var height = Mathf.Max(1f, Screen.height);

        var deltaNormalized = new Vector2((endPos.x - startPos.x) / width, (endPos.y - startPos.y) / height);

        return deltaNormalized.magnitude > maxMoveThresholdPercent;
    }
}