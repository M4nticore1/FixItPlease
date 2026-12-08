using UnityEngine;

public abstract class ContextSubPanel : MonoBehaviour
{
    protected virtual void Awake()
    {

    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    protected abstract void HandleShown();

    protected abstract void HandleHidden();
}