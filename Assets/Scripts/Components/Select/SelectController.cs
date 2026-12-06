using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SelectController : MonoBehaviour, IClickable
{
    [Serializable]
    public enum OutsideClickType
    {
        None,
        Transform,
        Root
    }

    private PlayerPointerClickRaycaster PointerClickRaycaster => PlayerPointerClickRaycaster.Instance;

    public static SelectController LastSelected = null;

    [SerializeField] private bool isSelected = false;
    public bool IsSelected => isSelected;

    [SerializeField] private OutsideClickType deselectOnClickOutsideType = OutsideClickType.None;
    public OutsideClickType DeselectOnClickOutsideType => deselectOnClickOutsideType;

    [SerializeField] private bool deselectOnOtherSelection = true;
    public bool DeselectOnOtherSelection => deselectOnOtherSelection;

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

    public static event Action<SelectController> OnGlobalSelected;
    public static event Action<SelectController> OnGlobalDeselected;

    private void Awake()
    {
        if (selectCollider == null) {
            Debug.LogError($"selectCollider is not valid at {this}!");
        }
    }

    private void OnEnable()
    {
        PointerClickRaycaster.OnClicked += HandleClicked;
        OnGlobalSelected += HandleGlobalSelected;
    }

    private void OnDisable()
    {
        PointerClickRaycaster.OnClicked -= HandleClicked;
        OnGlobalSelected -= HandleGlobalSelected;
    }

    public void SetSelected(bool value)
    {
        if (value == isSelected) return;

        isSelected = value;

        UpdateColliderEnabled();

        if (value) {
            LastSelected = this;

            OnSelected?.Invoke();
            OnGlobalSelected?.Invoke(this);
        }
        else {
            OnDeselected?.Invoke();
            OnGlobalDeselected?.Invoke(this);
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

    private void HandleClicked(PointerRaycastHit hit)
    {
        if (ShouldHitDeselect(hit)) {
            SetSelected(false);
        }
    }

    // Events
    private void HandleGlobalSelected(SelectController selectController)
    {
        if (deselectOnOtherSelection && LastSelected != this) {
            SetSelected(false);
        }
    }

    private bool ShouldHitDeselect(PointerRaycastHit hit)
    {
        if (hit.uiHit != null) return false;

        var go = hit.gameObject;
        if (hit.gameObject != null) {
            if (deselectOnClickOutsideType == OutsideClickType.Transform && go != gameObject)
                return true;
            if (deselectOnClickOutsideType == OutsideClickType.Root && go.transform.root != transform.root)           
                return true;
        }

        return false;
    }
}