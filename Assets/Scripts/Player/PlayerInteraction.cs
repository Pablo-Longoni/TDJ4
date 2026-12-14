
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private Interactable _currentInteractable;
    private PlayerInputReader _input;

    private readonly HashSet<Interactable> _nearbyInteractables = new();

    private bool _interactButtonHandled;

    private void Awake()
    {
        _input = FindFirstObjectByType<PlayerInputReader>();
    }

    private void Update()
    {
        UpdateClosestInteractable();

        if (_input == null) return;

        bool interactPressed = _input.GrabPressed || Input.GetKey(KeyCode.F);

        if (interactPressed && !_interactButtonHandled)
        {
            if (_currentInteractable != null)
                _currentInteractable.Interact();

            _interactButtonHandled = true;
        }
        else if (!interactPressed)
        {
            _interactButtonHandled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Interactable interactable = other.GetComponentInParent<Interactable>();

        if (interactable != null)
            _nearbyInteractables.Add(interactable);
    }

    private void OnTriggerExit(Collider other)
    {
        Interactable interactable = other.GetComponentInParent<Interactable>();

        if (interactable != null)
            _nearbyInteractables.Remove(interactable);
    }

    private void UpdateClosestInteractable()
    {
        Interactable closest = null;
        float closestDistance = Mathf.Infinity;

        foreach (Interactable interactable in _nearbyInteractables)
        {
            if (interactable == null) continue;

            float distance = Vector3.Distance(
                transform.position,
                interactable.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = interactable;
            }
        }

        if (_currentInteractable == closest) return;

        if (_currentInteractable != null)
            _currentInteractable.OnLoseFocus();

        _currentInteractable = closest;

        if (_currentInteractable != null)
            _currentInteractable.OnFocus();
    }
}
