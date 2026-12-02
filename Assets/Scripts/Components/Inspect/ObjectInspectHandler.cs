using UnityEngine;

public class ObjectInspectHandler : MonoBehaviour
{
    private PlayerObjectInspectController PlayerInspectController => PlayerObjectInspectController.Instance;

    [SerializeField] private SelectController selectController;
    [SerializeField] private Transform inspectPivot;

    [SerializeField] private float inspectDistance = 1f;
    public float InspectDistance => inspectDistance;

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
        var position = inspectPivot.position;
        position = Vector3.Lerp(position, PlayerInspectController.InspectPoint.position, inspectMoveSpeed * Time.deltaTime);

        inspectPivot.position = position;
    }

    private void MoveToInitialPosition()
    {
        var position = inspectPivot.localPosition;
        position = Vector3.Lerp(position, Vector3.zero, inspectMoveSpeed * Time.deltaTime);

        inspectPivot.localPosition = position;
    }

    private void HandleSelected()
    {
        selectController.IsClickable = false;

        PlayerInspectController.TrySetInspectObject(this);
    }

    private void HandleDeselected()
    {
        selectController.IsClickable = true;

        PlayerInspectController.TryRemoveInspectObject(this);
    }
}