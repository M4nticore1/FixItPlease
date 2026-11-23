using UnityEngine;

public class ObjectInspectComponent : MonoBehaviour
{
    [SerializeField] private SelectController selectController;

    private void Awake()
    {
        if (selectController == null) {
            Debug.LogError($"selectController is not valid!");
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        if (selectController != null) {
            selectController.OnSelected += HandleSelected;
            selectController.OnDeselected += HandleDeselected;
        }
    }

    private void OnDisable()
    {
        if (selectController != null) {
            selectController.OnSelected -= HandleSelected;
            selectController.OnDeselected -= HandleDeselected;
        }
    }

    private void Update()
    {
        if (selectController.IsSelected) {

        }
        else {

        }
    }

    private void HandleSelected()
    {

    }

    private void HandleDeselected()
    {

    }
}