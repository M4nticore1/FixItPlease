using System;
using UnityEngine;

[Serializable]
public struct ModuleDamageEntry
{
    public DeviceModuleDamageType damageType;
    public float damageChance;
    public bool isFixible;
}

[CreateAssetMenu(fileName = "DeviceModuleDefinition", menuName = "Scriptable Objects/DeviceModuleDefinition")]
public class DeviceModuleDefinition : ScriptableObject
{
    [Header("Main")]
    [SerializeField] private DeviceModule modulePrefab;
    public DeviceModule ModulePrefab => modulePrefab;

    [Header("Damage")]
    [SerializeField] private DeviceModuleDamageType damageType = DeviceModuleDamageType.None;
    public DeviceModuleDamageType DamageType => damageType;

    [SerializeField] private float damageChance = 0.1f;
    public float DamageChance => damageChance;

    [SerializeField] private bool isFixible = true;
    public bool IsFixible => isFixible;
}