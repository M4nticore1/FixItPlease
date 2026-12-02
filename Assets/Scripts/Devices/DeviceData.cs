using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

[Serializable]
public class DeviceData
{
    [SerializeField] private DeviceId deviceId;
    public DeviceId DeviceId {  get { return deviceId; } set { deviceId = value; } }

    [SerializeField] private List<DeviceModuleData> modulesData;
    public List<DeviceModuleData> ModulesData {
        get {
            if (modulesData == null) {
                modulesData = new();
            }

            return modulesData;
        }
        set {
            modulesData = value;
        }
    }

    public static DeviceData Default()
    {
        return new DeviceData();
    }

    public static DeviceData Random(Device device, int minDamagedModulesCount = 1)
    {
        if (device == null || device.Definition == null || device.ModuleSlots == null) {
            Debug.LogError("Device, Definition or ModuleSlots is not valid!");
            return Default();
        }

        var slotCount = device.ModuleSlots.Count;
        minDamagedModulesCount = Mathf.Clamp(minDamagedModulesCount, 0, slotCount);

        var deviceData = new DeviceData
        {
            deviceId = device.Definition.DeviceId
        };

        var damagedCount = 0;
        var undamagedDataIndices = new List<int>();

        for (int i = 0; i < slotCount; i++) {
            var deviceModuleData = GenerateDeviceModuleData(device, i, false);
            if (deviceModuleData == null)
                continue;

            deviceData.ModulesData.Add(deviceModuleData);

            if (deviceModuleData.DamageType != DeviceModuleDamageType.None) {
                damagedCount++;
            }
            else {
                undamagedDataIndices.Add(deviceData.ModulesData.Count - 1);
            }
        }

        while (damagedCount < minDamagedModulesCount && undamagedDataIndices.Count > 0) {
            var randomListIndex = UnityEngine.Random.Range(0, undamagedDataIndices.Count);
            var dataIndex = undamagedDataIndices[randomListIndex];
            undamagedDataIndices.RemoveAt(randomListIndex);

            var damagedModuleData = GenerateDeviceModuleData(device, dataIndex, true);
            if (damagedModuleData != null && damagedModuleData.DamageType != DeviceModuleDamageType.None) {
                deviceData.ModulesData[dataIndex] = damagedModuleData;
                damagedCount++;
            }
        }

        return deviceData;
    }

    private static DeviceModuleData GenerateDeviceModuleData(Device device, int slotIndex, bool onlyDamaged)
    {
        var slot = device.ModuleSlots[slotIndex];
        if (slot == null) {
            Debug.LogError("Slot is not valid!");
            return null;
        }

        if (slot.DevicesByDamage == null || slot.DevicesByDamage.Count == 0) {
            Debug.LogError($"Slot {slotIndex} has no DevicesByDamage!");
            return null;
        }

        var query = slot.DevicesByDamage.Keys.Select(entry => entry.damage);
        if (onlyDamaged) {
            query = query.Where(damage => damage.damageType != DeviceModuleDamageType.None);
        }

        var damagesArray = query.ToArray();
        if (damagesArray.Length == 0) {
            return null;
        }

        var deviceModuleData = DeviceModuleData.Random(damagesArray);
        if (deviceModuleData == null) {
            Debug.LogError("DeviceModuleData is not valid!");
        }

        return deviceModuleData;
    }
}