using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public abstract class AnimatedPanel : MonoBehaviour, IOpenable
{
    private PlayerInputHandler InputHandler => PlayerInputHandler.Instance;
    private PlayerInteractionHandler InteractionHandler => PlayerInteractionHandler.Instance;

    private RectTransform rectTransform;
    public RectTransform RectTransform => rectTransform != null ? rectTransform : GetComponent<RectTransform>();

    [Header("Animation")]
    [SerializeField] private CloseMethod closeMethod = CloseMethod.Click;

    [SerializeField] private float animationSpeed = 10f;
    public float AnimationSpeed => animationSpeed;

    [SerializeField] private RectTransform contentRoot;
    public RectTransform ContentRoot => contentRoot;

    [SerializeField] private bool hideWhenClosed = false;
    public bool HideWhenClosed => hideWhenClosed;

    [SerializeField] private bool isShown = false;
    public bool IsShown => isShown;

    public bool IsUnderAnimation => IsShown ? animationProgress < 1f : animationProgress > 0f;

    private float animationProgress = 0f;

    private Vector2 pressPossition;
    private Vector2 releasePossition;
    private int openedFrame = 0;

    protected List<Transform> content = new List<Transform>();

    public event Action OnShown;
    public event Action OnHidden;

    protected virtual void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    protected virtual void OnEnable()
    {
        if (InputHandler != null) {
            InputHandler.InteractIA.started += HandlePress;
            InputHandler.InteractIA.canceled += HandleRelease;
        }
    }

    protected virtual void OnDisable()
    {
        if (InputHandler != null) {
            InputHandler.InteractIA.started -= HandlePress;
            InputHandler.InteractIA.canceled -= HandleRelease;
        }
    }

    protected virtual void Start()
    {
        FillContent();
        StartCoroutine(UpdateContentRootEnabledEndOfFrame());
    }

    private void Update()
    {
        var targetProgress = isShown ? 1f : 0f;

        if (!Mathf.Approximately(animationProgress, targetProgress)) {
            animationProgress = Mathf.Lerp(animationProgress, targetProgress, animationSpeed * Time.deltaTime);

            if (Mathf.Abs(animationProgress - targetProgress) < 0.001f) {
                animationProgress = targetProgress;
            }

            SetAnimationProgress(animationProgress);
            UpdateContentRootEnabled();
        }
    }

    public abstract void SetAnimationProgress(float progress);

    protected abstract void HandleShown();

    protected abstract void HandleHidden();

    public void Show()
    {
        isShown = true;
        openedFrame = Time.frameCount;

        UpdateContentRootEnabled();
        HandleShown();

        OnShown?.Invoke();
    }

    public void Hide()
    {
        isShown = false;

        HandleHidden();
        OnHidden?.Invoke();
    }

    private void TryClose()
    {
        var results = new List<RaycastResult>();
        PointerUtils.GetRaycastUIResults(results);

        if (IsClickedOutsideMenu(results)) {
            Hide();
        }
    }

    private void FillContent()
    {
        content = GetComponentsInChildren<Transform>(true).ToList();
    }

    private void UpdateContentRootEnabled()
    {
        SetContentRootEnabled(ShouldSetContentActive());
    }

    private void SetContentRootEnabled(bool value)
    {
        contentRoot.gameObject.SetActive(value);
    }

    private void HandlePress(InputAction.CallbackContext ctx)
    {
        pressPossition = PointerUtils.GetCurrentInputPosition();
    }

    private void HandleRelease(InputAction.CallbackContext ctx)
    {
        if (!IsShown) return;
        if (Time.frameCount == openedFrame) return;
        if (closeMethod == CloseMethod.None) return;

        releasePossition = PointerUtils.GetCurrentInputPosition();

        if (closeMethod == CloseMethod.OnePointClick && releasePossition != pressPossition) return;
        if (InteractionHandler.StartPressedObject != PointerUtils.GetRaycastUIResult().gameObject) return;

        TryClose();
    }

    private bool ShouldSetContentActive()
    {
        if (isShown) return true;
        if (IsUnderAnimation) return true;

        return false;
    }

    private bool IsClickedOutsideMenu(List<RaycastResult> results)
    {
        foreach (var hit in results) {
            if (!hit.gameObject.transform.IsChildOf(transform)) continue;

            return false;
        }
        return true;
    }

    private IEnumerator UpdateContentRootEnabledEndOfFrame()
    {
        yield return null;

        UpdateContentRootEnabled();
    }
}