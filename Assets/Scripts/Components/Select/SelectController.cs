using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SelectController : MonoBehaviour, IClickable
{
    [SerializeField] private bool isSelected = false;
    public bool IsSelected => isSelected;

    // IClickable
    [SerializeField] private bool isClickable = true;
    public bool IsClickable { get { return isClickable; } set { isClickable = value; } }

    public event Action OnSelected;
    public event Action OnDeselected;
    public event Action OnClicked;

    public void SetSelected(bool value)
    {
        isSelected = value;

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
}