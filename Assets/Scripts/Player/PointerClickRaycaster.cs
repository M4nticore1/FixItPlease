using UnityEngine;
using UnityEngine.InputSystem;

public class PointerClickRaycaster : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] PlayerInputHandler inputHandler;

    [Header("Params")]
    [SerializeField] private float maxDistance = 100f;
    [SerializeField] private LayerMask layerMask = ~0;

    private void Awake()
    {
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

        if (Physics.Raycast(ray, out var hit, maxDistance, layerMask, QueryTriggerInteraction.Ignore)) {
            if (hit.collider.TryGetComponent<IClickable>(out var clickable)) {
                clickable.Click();
            }
        }
    }
}