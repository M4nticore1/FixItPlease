using UnityEngine;

public enum DeviceId
{
    CRT_TV,
}

[CreateAssetMenu(fileName = "DeviceDefinition", menuName = "Scriptable Objects/DeviceDefinition")]
public class DeviceDefinition : ScriptableObject
{
    [SerializeField] private DeviceId deviceId = DeviceId.CRT_TV;
    public DeviceId DeviceId => deviceId;
}