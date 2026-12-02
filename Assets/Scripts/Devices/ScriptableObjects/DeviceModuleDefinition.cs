using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct ModuleDamageEntry
{
    public DeviceModuleDamageType damageType;
    public float damageChance;
}

[CreateAssetMenu(fileName = "DeviceModuleDefinition", menuName = "Scriptable Objects/DeviceModuleDefinition")]
public class DeviceModuleDefinition : ScriptableObject
{
    [SerializeField] private ModuleDamageEntry[] possibleDamages;
    public IReadOnlyList<ModuleDamageEntry> PossibleDamages => possibleDamages;
}