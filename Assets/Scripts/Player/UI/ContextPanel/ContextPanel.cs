using UnityEngine;

public class ContextPanel : MonoBehaviour
{
    private static ContextPanel instance;
    public static ContextPanel Instance => instance ??= FindAnyObjectByType<ContextPanel>();

    [SerializeField] private SlideAnimatedPanel slidePanel;

    private ContextSubPanel currentShownPanel;

    private void Awake()
    {
        if (instance != null && instance != this) {
            Debug.LogError("Instance is not null!");
            return;
        }

        instance = this;
    }

    public void Show(ContextSubPanel panel)
    {
        if (panel == null) {
            Debug.LogError("ContextSubPanel is not valid!");
            return;
        }

        if (currentShownPanel != null) {
            currentShownPanel.Hide();
        }

        slidePanel.Show();
        panel.Show();

        currentShownPanel = panel;
    }

    public void Hide()
    {
        if (currentShownPanel != null) {
            currentShownPanel.Hide();
            currentShownPanel = null;
        }
    }
}