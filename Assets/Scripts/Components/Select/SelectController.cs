using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SelectController : MonoBehaviour, IClickable
{
    private PlayerPointerClickRaycaster PointerClickRaycaster => PlayerPointerClickRaycaster.Instance;

    [SerializeField] private bool isSelected = false;
    public bool IsSelected => isSelected;

    [SerializeField] private bool deselectOnClickOutside = true;
    public bool DeselectOnClickOutside => deselectOnClickOutside;

    [Header("Clickable")]
    [SerializeField] private bool isClickable = true;
    public bool IsClickable { get { return isClickable; } set { isClickable = value; } }

    [Header("Collider")]
    [SerializeField] private Collider selectCollider;
    public Collider SelectCollider => selectCollider;

    [SerializeField] private bool disableColliderOnSelect = false;
    public bool DisableColliderOnSelect => disableColliderOnSelect;

    public event Action OnSelected;
    public event Action OnDeselected;
    public event Action OnClicked;

    private void Awake()
    {
        if (selectCollider == null) {
            Debug.LogError($"selectCollider is not valid at {this}!");
        }
    }

    private void OnEnable()
    {
        PointerClickRaycaster.OnClicked += HandleClicked;
    }

    private void OnDisable()
    {
        PointerClickRaycaster.OnClicked -= HandleClicked;
    }

    public void SetSelected(bool value)
    {
        isSelected = value;

        UpdateColliderEnabled();

        if (value) {
            OnSelected?.Invoke();
        }
        else {
            OnDeselected?.Invoke();
        }
    }

    // IClickable
    public void Click()
    {
        if (!isClickable) return;

        SetSelected(!isSelected);

        OnClicked?.Invoke();
    }

    private void UpdateColliderEnabled()
    {
        if (disableColliderOnSelect) {
            selectCollider.enabled = !isSelected;
        }
    }

    private void HandleClicked(ClickData data)
    {
        if (!deselectOnClickOutside) return;

        if (data.collider == null || data.collider.transform.root != transform.root) {
            SetSelected(false);
        }
    }
}