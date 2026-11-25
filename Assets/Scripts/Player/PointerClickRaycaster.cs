using System;
using UnityEngine;
using UnityEngine.InputSystem;

public struct ClickData
{
    public Collider collider;
}

public class PointerClickRaycaster : MonoBehaviour
{
    private static PointerClickRaycaster instance;
    public static PointerClickRaycaster Instance => instance ??= FindFirstObjectByType<PointerClickRaycaster>();

    [SerializeField] private Camera cam;
    [SerializeField] PlayerInputHandler inputHandler;

    [Header("Params")]
    [SerializeField] private float maxDistance = 100f;
    [SerializeField] private LayerMask layerMask = ~0;

    public event Action<ClickData> OnClicked;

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
            inputHandler.InteractIA.canceled += HandlePointerPressed;
        }
    }

    private void OnDisable()
    {
        if (inputHandler != null) {
            inputHandler.InteractIA.canceled -= HandlePointerPressed;
        }
    }

    public void HandlePointerPressed(InputAction.CallbackContext ctx)
    {
        var pointerPosition = Pointer.current.position.ReadValue();
        var ray = cam.ScreenPointToRay(pointerPosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance, layerMask, QueryTriggerInteraction.Ignore)) {
            if (hit.collider.TryGetComponent<IClickable>(out var clickable)) {
                clickable.Click();
            }
        }

        ClickData clickData = new() {
            collider = hit.collider
        };

        OnClicked?.Invoke(clickData);
    }
}