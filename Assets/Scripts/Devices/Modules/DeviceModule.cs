using System.Collections.Generic;
using UnityEngine;

public class DeviceModule : MonoBehaviour
{
    [SerializeField] List<ModuleDamageEntry> damageModulesData;

    public DeviceModuleDamageType CurrentDamageType = DeviceModuleDamageType.None;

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

        CurrentDamageType = data.DamageType;
    }
}