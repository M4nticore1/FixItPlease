using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DeviceModuleSlot : MonoBehaviour
{
    [SerializeField] private DeviceModuleDefinition[] possibleModules;

    private Dictionary<DeviceModuleDefinition, DeviceModule> devicesByDamage;
    public IReadOnlyDictionary<DeviceModuleDefinition, DeviceModule> DevicesByDamage {
        get {
            if (devicesByDamage == null) {
                devicesByDamage = new();

                foreach (var module in possibleModules) {
                    if (!devicesByDamage.TryAdd(module, module.ModulePrefab)) {
                        Debug.LogError($"Duplicate {module} in {this}, skipping.");
                    }
                }
            }

            return devicesByDamage;
        }
    }

    private DeviceModule spawnedModule;

    public void SpawnRandomModule()
    {
        SpawnModule(DeviceModuleData.Random(DevicesByDamage.Keys.ToArray()));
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
        return DevicesByDamage.FirstOrDefault(pair => pair.Key.DamageType == damageType).Value;
    }
}