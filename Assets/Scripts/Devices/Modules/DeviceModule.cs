using System;
using UnityEngine;

[RequireComponent(typeof(SelectController))]
public class DeviceModule : MonoBehaviour
{
    public static DeviceModule Selected { get; private set; }

    [SerializeField] private DeviceModuleDefinition definition;
    public DeviceModuleDefinition Definition => definition;

    [SerializeField] private SelectController selectController;
    public SelectController SelectController => selectController;

    public static event Action<DeviceModule> OnSelected;
    public static event Action<DeviceModule> OnDeselected;

    private void Awake()
    {
        if (definition == null) {
            Debug.LogError($"Definition is not valid at {this}!");
        }
        if (selectController == null) {
            Debug.LogError($"SelectController is not valid at {this}!");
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

    public static DeviceModule Create(DeviceModule prefab, Transform transform, DeviceModuleData data)
    {
        if (data == null) {
            Debug.LogError("Data is not valid!");
            return null;
        }

        var module = Instantiate(prefab, transform);
        module.Init(data);

        return module;
    }

    public void Init()
    {
        Init(DeviceModuleData.Default());
    }

    public void Init(DeviceModuleData data)
    {
        if (data == null) {
            Debug.LogError("Data is not valid!");
            Init();
            return;
        }


    }

    private void HandleSelected()
    {
        Selected = this;

        OnSelected?.Invoke(this);
    }

    private void HandleDeselected()
    {
        if (Selected != null && Selected == this) {
            Selected = null;
        }

        OnDeselected?.Invoke(this);
    }
}