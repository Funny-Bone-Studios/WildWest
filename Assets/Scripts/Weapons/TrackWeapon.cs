using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRGrabVelocityTracked : XRGrabInteractable
{
    private Vector3 originalScale;
    private Outline outlineVisual;
    public bool EnableOutlineOnDrop { private get; set; } = true;

    private void CheckForDynamicAttachment()
    {
        foreach (Transform child in transform)
        {
            if (child.name is not ("[Right Controller] Dynamic Attach" or "[Left Controller] Dynamic Attach")) continue;
            
            foreach (var selector in interactorsSelecting)
            {
                transform.SetParent(selector.transform); 
            }
        }
    }

protected override void Awake()
    {
        base.Awake();
        originalScale = transform.localScale;
    }

    protected override void OnSelectEntered(SelectEnterEventArgs interactor)
    {
        if (TryGetComponent(out Outline outline))
        {
            outlineVisual = outline;
        }
        ToggleOutline(false);
        
        SetParentToXRRig();
        base.OnSelectEntered(interactor);

        if (TryGetComponent(out Grenade grenade))
        {
            Drop();
            grenade.ResetScale();
            Grab();
        }
    }
    
    
    
    

    protected override void OnSelectExited(SelectExitEventArgs interactor)
    {
        base.OnSelectExited(interactor);
        
        if (interactorsSelecting.Count >= 1)
        {
            if (GameManager.Instance.currentState == GameManager.BoxState.InBox)
            {
                GameEvents.OnDroppedWeapon?.Invoke();
            }
            return;
        }
        
        SetParentToWorld();
        
        if (interactorsSelecting.Count == 0 && EnableOutlineOnDrop) // Check if no other hand is holding the object
        {
            ToggleOutline(true);
        }
        CheckForDynamicAttachment();
    }

    private void SetParentToXRRig()
    {
        foreach (var selector in interactorsSelecting)
        {
            transform.SetParent(selector.transform); 
        }
        
        if (TryGetComponent(out BaseGunManager gunManager))
        {
            gunManager.ChangeWeapon();

            if (GameManager.Instance.currentState == GameManager.BoxState.InBox)
            {
                Backpack.Instance.ChangeWeapon(gunManager.prefab);
            }
        }
        
        GameEvents.OnPickupWeapon?.Invoke(gameObject);
    }
    
    private IEnumerator SetParentToWorldCoroutine()
    {
        yield return null; // Wait for the next frame

        transform.SetParent(null);
        GameEvents.OnDroppedWeapon?.Invoke();
    }

    private void SetParentToWorld()
    {
        if (gameObject.activeSelf)
        {
            StartCoroutine(SetParentToWorldCoroutine());
        }
        
    }
    
    private void ToggleOutline(bool state)
    {
        if (outlineVisual == null) return;
        outlineVisual.enabled = state;
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);
        
        if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Fixed && isSelected && movementType == MovementType.VelocityTracking)
        {
            //transform.localScale = originalScale;
        }
    }
}
