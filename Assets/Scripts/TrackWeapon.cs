using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRGrabVelocityTracked : XRGrabInteractable
{
    private Vector3 originalScale;
    private GameObject axe;

    protected override void Awake()
    {
        base.Awake();
        originalScale = transform.localScale/2;
    }

    private void Start()
    {
        axe = gameObject;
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
    }

    public void SetParentToXRRig()
    {
        transform.SetParent(interactorsSelecting[0].transform);
    }

    public void SetParentToWorld()
    {
        transform.SetParent(null);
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
