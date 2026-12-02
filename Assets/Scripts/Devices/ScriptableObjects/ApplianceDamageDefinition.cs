using UnityEngine;

public enum DeviceModuleDamageType
{
    None,
    Crack,
    Smoking,
    Burning,
    Sparking,
}

[CreateAssetMenu(fileName = "ApplianceDamageDefinition", menuName = "Scriptable Objects/ApplianceDamageDefinition")]
public class ApplianceDamageDefinition : ScriptableObject
{
    [SerializeField] private DeviceModuleDamageType damageType;
    public DeviceModuleDamageType DamageType => damageType;

    [SerializeField] private float damageChance = 0.1f;
    public float DamageChance => damageChance;
}