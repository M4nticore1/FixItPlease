using UnityEngine;

public class CameraFOVHandler : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float minFov = 45f;
    [SerializeField] private float maxFov = 60f;

    [Header("AspectRatio")]
    [SerializeField] private Vector2 firstScreenAspectRatio = new Vector2(9f, 16f);
    [SerializeField] private Vector2 secondScreenAspectRatio = new Vector2(16f, 9f);

    private int lastWidth;
    private int lastHeight;

    private void Awake()
    {
        if (mainCamera == null) {
            Debug.LogError("MainCamera is not valid!");
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (mainCamera == null) return;

        var width = Screen.width;
        var height = Screen.height;

        if (width == lastWidth && height == lastHeight) return;
        if (height <= 0 || firstScreenAspectRatio.y <= 0f || secondScreenAspectRatio.y <= 0f) return;

        var currentAlpha = (float)width / height;
        var firstAlpha = firstScreenAspectRatio.x / firstScreenAspectRatio.y;
        var secondAlpha = secondScreenAspectRatio.x / secondScreenAspectRatio.y;

        var denominator = secondAlpha - firstAlpha;
        var alpha = Mathf.Approximately(denominator, 0f) ? 0f : Mathf.Clamp01((currentAlpha - firstAlpha) / denominator);

        mainCamera.fieldOfView = Mathf.Lerp(minFov, maxFov, alpha);

        lastWidth = width;
        lastHeight = height;
    }
}