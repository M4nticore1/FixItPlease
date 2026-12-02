using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public struct DeviceSlotEntry
{
    public ModuleDamageEntry damage;
    public DeviceModule modulePrefab;
}

public class DeviceModuleSlot : MonoBehaviour
{
    [SerializeField] private DeviceSlotEntry[] deviceModules;

    private Dictionary<DeviceSlotEntry, DeviceModule> devicesByDamage;
    public IReadOnlyDictionary<DeviceSlotEntry, DeviceModule> DevicesByDamage {
        get {
            if (devicesByDamage == null) {
                devicesByDamage = new();

                foreach (var entry in deviceModules) {
                    if (!devicesByDamage.TryAdd(entry, entry.modulePrefab)) {
                        Debug.LogError($"Duplicate {entry} in {this}, skipping.");
                    }
                }
            }

            return devicesByDamage;
        }
    }

    private DeviceModule spawnedModule;

    public void SpawnRandomModule()
    {
        SpawnModule(DeviceModuleData.Random(DevicesByDamage.Keys.Select(x => x.damage).ToArray()));
    }

    public void SpawnModule(DeviceModuleData data)
    {
        if (TryDestroyModule()) {
            Debug.LogError("SpawnedModule is not null!");
        }

        if (data == null) {
            Debug.LogError("Data is not valid!");
            SpawnRandomModule();
            return;
        }

        spawnedModule = DeviceModule.Create(TryGetDamagedModule(data.DamageType), transform, data);
    }

    public bool TryDestroyModule()
    {
        if (spawnedModule == null) return false;

        Destroy(spawnedModule);

        return true;
    }

    private DeviceModule TryGetDamagedModule(DeviceModuleDamageType damageType)
    {
        return DevicesByDamage.FirstOrDefault(pair => pair.Key.damage.damageType == damageType).Value;
    }
}