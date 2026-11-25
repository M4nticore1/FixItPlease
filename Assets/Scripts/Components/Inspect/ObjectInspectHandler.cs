using UnityEngine;

public class ObjectInspectHandler : MonoBehaviour
{
    private PlayerObjectInspectController PlayerInspectController => PlayerObjectInspectController.Instance;

    [SerializeField] private SelectController selectController;
    [SerializeField] private float inspectMoveSpeed = 12f;

    private void Awake()
    {
        if (PlayerInspectController == null) {
            Debug.LogError($"PlayerInspectController is not valid!");
            enabled = false;
            return;
        }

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
            MoveToInspectPosition();
        }
        else {
            MoveToInitialPosition();
        }
    }

    private void MoveToInspectPosition()
    {
        var position = transform.position;
        position = Vector3.Lerp(position, PlayerInspectController.InspectPoint.position, inspectMoveSpeed * Time.deltaTime);

        transform.position = position;
    }

    private void MoveToInitialPosition()
    {
        var position = transform.localPosition;
        position = Vector3.Lerp(position, Vector3.zero, inspectMoveSpeed * Time.deltaTime);

        transform.localPosition = position;
    }

    private void HandleSelected()
    {
        selectController.IsClickable = false;
    }

    private void HandleDeselected()
    {
        selectController.IsClickable = true;
    }
}