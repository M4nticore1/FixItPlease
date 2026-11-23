using System;
using UnityEngine;

public class PlayerObjectInspectController : MonoBehaviour
{
    public ObjectInspectComponent CurrentInspectObject {  get; private set; }

    public event Action<ObjectInspectComponent> OnInspectObjectSet;
    public event Action<ObjectInspectComponent> OnInspectObjectRemoved;

    public bool TrySetInspectObject(ObjectInspectComponent component)
    {
        if (CurrentInspectObject != null)
            return false;

        CurrentInspectObject = component;

        OnInspectObjectSet?.Invoke(component);

        return true;
    }

    public bool TryRemoveInspectObject(ObjectInspectComponent component)
    {
        if (component != CurrentInspectObject)
            return false;

        var lastObject = CurrentInspectObject;
        CurrentInspectObject = null;

        OnInspectObjectRemoved?.Invoke(lastObject);

        return true;
    }
}