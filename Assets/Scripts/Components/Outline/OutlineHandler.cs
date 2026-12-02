using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class OutlineHandler : MonoBehaviour
{
    [SerializeField] private SelectController selectController;

    private Dictionary<GameObject, int> layers = new Dictionary<GameObject, int>();

    private void OnEnable()
    {
        selectController.OnSelected += HandleSelected;
        selectController.OnDeselected += HandleDeselected;
    }

    private void OnDisable()
    {
        selectController.OnSelected -= HandleSelected;
        selectController.OnDeselected -= HandleDeselected;
    }

    private void HandleSelected()
    {
        layers.Clear();

        var objects = TransformUtils.GetAllChildren(transform, ShouldInteract);

        if (ShouldInteract(gameObject)) {
            objects.Add(gameObject);
        }

        foreach (var child in objects) {
            if (child == null) continue;

            layers.Add(child, child.layer);
            child.layer = LayerMask.NameToLayer("Outline");
        }
    }

    private void HandleDeselected()
    {
        var objects = TransformUtils.GetAllChildren(transform, ShouldInteract);
        objects.Add(gameObject);

        foreach (var child in objects) {
            if (child == null) continue;

            if (layers.ContainsKey(child) && layers[child] != LayerMask.NameToLayer("Outline")) {
                child.layer = layers[child];
            }
            else {
                child.layer = LayerMask.NameToLayer("Default");
            }
        }
    }

    private bool ShouldInteract(GameObject transform)
    {
        if (transform.GetComponent<UIBehaviour>() != null) return false;
        if (transform.GetComponent<ParticleSystem>() != null) return false;
        if (transform.GetComponent<IgnoreOutline>() != null) return false;

        var selectComponent = transform.GetComponent<OutlineHandler>();
        if (selectComponent != null && selectComponent != this) return false;

        return true;
    }
}