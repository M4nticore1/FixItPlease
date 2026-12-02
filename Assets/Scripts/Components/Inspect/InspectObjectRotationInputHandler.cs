using UnityEngine;
using UnityEngine.InputSystem;

public class InspectObjectRotationInputHandler : MonoBehaviour
{
    private PlayerInputHandler PlayerInputHandler => PlayerInputHandler.Instance;

    [SerializeField] private InspectObjectRotationController rotationController;
    [SerializeField] private SelectController selectController;

    [Header("Params")]
    [SerializeField] private float rotationPower = 2f;

    private void Awake()
    {
        if (PlayerInputHandler == null) {
            Debug.LogError("PlayerInputHandler is not valid!");
            enabled = false;
            return;
        }

        if (rotationController == null) {
            Debug.LogError("rotationController is not valid!");
            enabled = false;
            return;
        }

        if (selectController == null) {
            Debug.LogError("selectController is not valid!");
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        if (PlayerInputHandler != null) {
            PlayerInputHandler.LookIA.performed += OnLookPerformed;
        }
    }

    private void OnDisable()
    {
        if (PlayerInputHandler != null) {
            PlayerInputHandler.LookIA.performed -= OnLookPerformed;
        }
    }

    private void OnLookPerformed(InputAction.CallbackContext ctx)
    {
        var value = ctx.ReadValue<Vector2>();

        TryAddRotation(value);
    }

    private void TryAddRotation(Vector2 value)
    {
        if (!ShouldRotate()) return;

        rotationController.AddTargetRotation(value * rotationPower);
    }

    private bool ShouldRotate()
    {
        if (!selectController.IsSelected) return false;
        if (!PlayerInputHandler.InteractIA.IsPressed()) return false;

        return true;
    }
}