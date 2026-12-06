using UnityEngine;

public abstract class DeviceModuleContextPanel : MonoBehaviour
{
    [Header("Main")]
    [SerializeField] private AnimatedPanel animatedPanel;

    protected virtual void Awake()
    {

    }

    public void Show(DeviceModule module)
    {
        if (module == null) {
            Debug.LogError("Module is not valid!");
            return;
        }

        animatedPanel.Show();
        HandleShown(module);
    }

    public void Hide(DeviceModule module)
    {
        if (module == null) {
            Debug.LogError("Module is not valid!");
            return;
        }

        animatedPanel.Hide();
        HandleHidden(module);
    }

    protected abstract void HandleShown(DeviceModule module);

    protected abstract void HandleHidden(DeviceModule module);
}