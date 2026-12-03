using UnityEngine;

public class ToolsContextPanel : MonoBehaviour
{
    private DeviceModule SelectedDeviceModule = DeviceModule.Selected;

    private void OnEnable()
    {
        DeviceModule.OnSelected += HandleDeviceModuleSelected;
        DeviceModule.OnDeselected += HandleDeviceModuleDeselected;
    }

    private void OnDisable()
    {
        DeviceModule.OnSelected -= HandleDeviceModuleSelected;
        DeviceModule.OnDeselected -= HandleDeviceModuleDeselected;
    }

    private void Show()
    {

    }

    private void Hide()
    {

    }

    private void UpdateShown()
    {
        if (SelectedDeviceModule != null) {
            Show();
        }
        else {
            Hide();
        }
    }

    private void HandleDeviceModuleSelected(DeviceModule module)
    {
        UpdateShown();
    }

    private void HandleDeviceModuleDeselected(DeviceModule module)
    {
        UpdateShown();
    }
}