using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class DeviceModuleData
{
    [SerializeField] private DeviceModuleDamageType damageType = DeviceModuleDamageType.None;
    public DeviceModuleDamageType DamageType { get { return damageType; } set { damageType = value; } }

    public static DeviceModuleData Default()
    {
        return new DeviceModuleData();
    }

    public static DeviceModuleData Random(IReadOnlyList<DeviceModuleDefinition> possibleDamages)
    {
        if (possibleDamages == null || possibleDamages.Count == 0) {
            return Default();
        }

        var maxChance = possibleDamages.Sum(x => Math.Max(0f, x.DamageChance));

        if (maxChance <= 0f) {
            var fallbackIndex = UnityEngine.Random.Range(0, possibleDamages.Count);

            return new DeviceModuleData
            {
                DamageType = possibleDamages[fallbackIndex].DamageType
            };
        }

        var targetChance = UnityEngine.Random.Range(0f, maxChance);
        var cumulativeChance = 0f;
        var damageIndex = possibleDamages.Count - 1;

        for (int i = 0; i < possibleDamages.Count; i++) {
            cumulativeChance += Math.Max(0f, possibleDamages[i].DamageChance);

            if (targetChance < cumulativeChance) {
                damageIndex = i;
                break;
            }
        }

        return new DeviceModuleData
        {
            DamageType = possibleDamages[damageIndex].DamageType
        };
    }
}