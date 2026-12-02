using System.Collections.Generic;
using UnityEngine;

public enum DeviceDamageType
{
    None,
    Burning,
    Sparking,
}

public class Device : MonoBehaviour
{
    [SerializeField] private DeviceDefinition definition;
    public DeviceDefinition Definition => definition;

    [SerializeField] private DeviceModuleSlot[] moduleSlots;
    public IReadOnlyList<DeviceModuleSlot> ModuleSlots => moduleSlots;

    public bool IsInited { get; private set; } = false;

    private void Start()
    {
        if (!IsInited) {
            InitRandom();
        }
    }

    public void InitDefault()
    {
        Init(DeviceData.Default());
    }

    public void InitRandom()
    {
        Init(DeviceData.Random(this));
    }

    public void Init(DeviceData deviceData)
    {
        if (deviceData == null) {
            Debug.LogError($"ModuleData is not valid at {this}!");
            InitRandom();
            return;
        }

        if (moduleSlots == null) {
            Debug.LogError($"ModuleSlots is null at {name}!");
            return;
        }

        var modulesData = deviceData.ModulesData;
        if (modulesData == null) {
            Debug.LogError($"ModulesData is null at {name}!");
        }

        for (int i = 0; i < moduleSlots.Length; i++) {
            var moduleSlot = moduleSlots[i];

            if (moduleSlot == null)
                continue;

            var moduleData = (modulesData != null && i < modulesData.Count && modulesData[i] != null) ? modulesData[i] : DeviceModuleData.Default();

            moduleSlot.SpawnModule(moduleData);
        }

        IsInited = true;
    }
}