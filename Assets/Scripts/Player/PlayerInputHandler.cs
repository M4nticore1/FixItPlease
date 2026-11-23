using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private static PlayerInputHandler instance;
    public static PlayerInputHandler Instance => instance ??= FindFirstObjectByType<PlayerInputHandler>();

    [SerializeField] private InputActionAsset inputActionAsset;

    private InputActionMap playerInputActionMap;

    private InputAction lookIA;
    public InputAction LookIA => lookIA ??= GetInputAction("Look");

    private InputAction interactIA;
    public InputAction InteractIA => interactIA ??= GetInputAction("Interact");

    private void Awake()
    {
        if (instance != null && instance != this) {
            Debug.LogError("Instance is not null!");
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private InputAction GetInputAction(string inputActionName)
    {
        if (inputActionAsset != null) {
            playerInputActionMap ??= inputActionAsset.FindActionMap("Player");

            if (playerInputActionMap != null) {
                var inputAction = playerInputActionMap.FindAction(inputActionName);

                if (inputAction == null) {
                    Debug.LogError($"Action '{inputActionName}' not found in {playerInputActionMap}!");
                }

                return inputAction;
            }
            else {
                Debug.LogError("PlayerInputActionMap is not valid!");
            }
        }
        else {
            Debug.LogError("InputActionAsset is not valid!");
        }

        return null;
    }
}