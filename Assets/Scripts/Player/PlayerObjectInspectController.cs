using System;
using UnityEngine;

public class PlayerObjectInspectController : MonoBehaviour
{
    private static PlayerObjectInspectController instance;
    public static PlayerObjectInspectController Instance => instance ??= FindFirstObjectByType<PlayerObjectInspectController>();

    [SerializeField] private PlayerPointerClickRaycaster pointerClickRaycaster;
    public PlayerPointerClickRaycaster PointerClickRaycaster => pointerClickRaycaster;

    [SerializeField] private Transform inspectPoint;
    public Transform InspectPoint => inspectPoint;

    public ObjectInspectHandler CurrentInspectObject {  get; private set; }

    public event Action<ObjectInspectHandler> OnInspectObjectSet;
    public event Action<ObjectInspectHandler> OnInspectObjectRemoved;

    private void Awake()
    {
        if (instance != null && instance != this) {
            Debug.LogError("Instance is not null!");
            Destroy(this);
            return;
        }

        if (inspectPoint == null) {
            Debug.LogError("inspectPoint is not valid!");
        }

        instance = this;
    }

    public bool TrySetInspectObject(ObjectInspectHandler component)
    {
        if (component == null) {
            Debug.LogError("ObjectInspectHandler is not valid!");
            return false;
        }

        CurrentInspectObject = component;
        UpdateInspectPointLength();

        OnInspectObjectSet?.Invoke(component);

        return true;
    }

    public bool TryRemoveInspectObject(ObjectInspectHandler component)
    {
        if (component != CurrentInspectObject)
            return false;

        RemoveInspectObject();

        return true;
    }

    public void RemoveInspectObject()
    {
        var lastObject = CurrentInspectObject;
        CurrentInspectObject = null;

        OnInspectObjectRemoved?.Invoke(lastObject);
    }

    private void UpdateInspectPointLength()
    {
        if (CurrentInspectObject != null) {
            var position = inspectPoint.localPosition;
            position.z = CurrentInspectObject.InspectDistance;

            inspectPoint.localPosition = position;
        }
    }
}