
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public abstract class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float _interactionRange = 2f;

    [Header("Interaction UI")]
    [SerializeField] private GameObject _interactionIcon;

    protected virtual void Awake()
    {
        SphereCollider trigger = GetComponent<SphereCollider>();

        trigger.isTrigger = true;
        trigger.radius = _interactionRange;

        if (_interactionIcon != null)
            _interactionIcon.SetActive(false);
    }

    public abstract void Interact();

    public virtual void OnFocus()
    {
        if (_interactionIcon != null)
            _interactionIcon.SetActive(true);
    }

    public virtual void OnLoseFocus()
    {
        if (_interactionIcon != null)
            _interactionIcon.SetActive(false);
    }

    protected void HideInteractionIcon()
    {
        if (_interactionIcon != null)
            _interactionIcon.SetActive(false);
    }
}
