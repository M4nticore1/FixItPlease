using UnityEngine;
using UnityEngine.UI;

public abstract class DeviceModuleContextButton : MonoBehaviour
{
    protected DeviceModule SelectedDeviceModule => DeviceModule.Selected;

    [SerializeField] private Button button;
    [SerializeField] private GameObject content;

    private void Awake()
    {
        if (button == null) {
            Debug.LogError($"Button is not valid at {this}!");
        }
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    protected virtual void Subscribe()
    {
        if (button != null) {
            button.onClick.AddListener(HandleClicked);
        }

        DeviceModule.OnSelected += HandleDeviceModuleSelected;
        DeviceModule.OnDeselected += HandleDeviceModuleDeselected;
    }

    protected virtual void Unsubscribe()
    {
        if (button != null) {
            button.onClick.RemoveListener(HandleClicked);
        }

        DeviceModule.OnSelected -= HandleDeviceModuleSelected;
        DeviceModule.OnDeselected -= HandleDeviceModuleDeselected;
    }

    private void UpdateShown(DeviceModule module)
    {
        content.SetActive(ShouldShown(module));
    }

    private void UpdateEnabled(DeviceModule module)
    {
        button.interactable = ShouldEnable(module);
    }

    private void HandleDeviceModuleSelected(DeviceModule module)
    {
        if (module == null)
            return;

        UpdateShown(module);
        UpdateEnabled(module);
    }

    private void HandleDeviceModuleDeselected(DeviceModule module)
    {
        if (module == null)
            return;

        UpdateShown(module);
        UpdateEnabled(module);
    }

    protected abstract void HandleClicked();

    protected abstract bool ShouldShown(DeviceModule module);

    protected abstract bool ShouldEnable(DeviceModule module);
}