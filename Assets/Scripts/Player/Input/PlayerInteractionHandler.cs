using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerInteractionHandler : MonoBehaviour
{
    private static PlayerInteractionHandler instance;
    public static PlayerInteractionHandler Instance => instance ??= FindFirstObjectByType<PlayerInteractionHandler>();

    public GameObject StartPressedObject {  get; private set; }

    [SerializeField] private PlayerInputHandler inputHandler;

    private void Awake()
    {
        if (Instance != null && Instance != this) {
            Debug.LogError("Instance is not null!");
            enabled = false;
            return;
        }

        if (inputHandler == null) {
            Debug.LogError("InputHandler is not valid!");
        }
    }

    private void OnEnable()
    {
        if (inputHandler != null) {
            inputHandler.InteractIA.started += HandlePress;
            inputHandler.InteractIA.canceled += HandleRelease;
        }
    }

    private void OnDisable()
    {
        if (inputHandler != null) {
            inputHandler.InteractIA.started -= HandlePress;
            inputHandler.InteractIA.canceled -= HandleRelease;
        }
    }

    private void HandlePress(InputAction.CallbackContext ctx)
    {
        var raycastResult = PointerUtils.GetRaycastUIResult();
        StartPressedObject = raycastResult.isValid ? raycastResult.gameObject : null;
    }

    private void HandleRelease(InputAction.CallbackContext ctx)
    {

    }
}