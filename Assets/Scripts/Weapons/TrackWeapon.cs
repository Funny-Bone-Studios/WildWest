using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRGrabVelocityTracked : XRGrabInteractable
{
    private Vector3 originalScale;

    private void CheckForDynamicAttachment()
    {
        foreach (Transform child in transform)
        {
            if (child.name is "[Right Controller] Dynamic Attach" or "[Left Controller] Dynamic Attach")
            {
                foreach (var selector in interactorsSelecting)
                {
                    transform.SetParent(selector.transform); 
                }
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
        SetParentToXRRig();
        base.OnSelectEntered(interactor);
    }

    protected override void OnSelectExited(SelectExitEventArgs interactor)
    {
        SetParentToWorld();
        base.OnSelectExited(interactor);
        CheckForDynamicAttachment();
    }

    private void SetParentToXRRig()
    {
        foreach (var selector in interactorsSelecting)
        {
            transform.SetParent(selector.transform); 
        }
        
        var gunManager = GetComponent<BaseGunManager>();
        if (gunManager == null) return;
        
        gunManager.ChangeWeapon();

        if (GameManager.Instance.currentState == GameManager.BoxState.InBox)
        {
            Backpack.Instance.ChangeWeapon(gunManager.prefab);
        }
        
        GameEvents.OnPickupWeapon?.Invoke();
    }

    private void SetParentToWorld()
    {
        transform.SetParent(null);
        GameEvents.OnDroppedWeapon?.Invoke();
        //Player.Instance.CurrentGun = null;
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);
        if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Fixed && isSelected && movementType == MovementType.VelocityTracking)
        {
            transform.localScale = originalScale;
        }
    }
}
