using System;
using UnityEngine;

public class PlayerObjectInspectController : MonoBehaviour
{
    private static PlayerObjectInspectController instance;
    public static PlayerObjectInspectController Instance => instance ??= FindFirstObjectByType<PlayerObjectInspectController>();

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
        if (CurrentInspectObject != null)
            return false;

        CurrentInspectObject = component;

        OnInspectObjectSet?.Invoke(component);

        return true;
    }

    public bool TryRemoveInspectObject(ObjectInspectHandler component)
    {
        if (component != CurrentInspectObject)
            return false;

        var lastObject = CurrentInspectObject;
        CurrentInspectObject = null;

        OnInspectObjectRemoved?.Invoke(lastObject);

        return true;
    }
}