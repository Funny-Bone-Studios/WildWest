using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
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

    private void Start()
    {
        outlineVisual.enabled = Settings.Instance.toggleItemOutlines;
        throwVelocityScale = 2f;
        throwAngularVelocityScale = 2f;
    }

    protected override void Awake()
    {
        base.Awake();
        
        if (TryGetComponent(out Outline outline))
        {
            outlineVisual = outline;
        }
        
        originalScale = transform.localScale;
        GameEvents.OnItemOutlinesChanged?.AddListener(ToggleOutline);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs interactor)
    {
        if (interactor.interactorObject.transform.name == "Left Controller")
        {
            HandManager.Instance.CloseLeftHand();
        }
        else if (interactor.interactorObject.transform.name == "Right Controller")
        {
            HandManager.Instance.CloseRightHand();
        }
        
        ToggleOutline(false);
        
        SetParentToXRRig();
        base.OnSelectEntered(interactor);
    }
    
    
    
    

    protected override void OnSelectExited(SelectExitEventArgs interactor)
    {
        base.OnSelectExited(interactor);
        
        Debug.Log(interactor.interactorObject.transform.name);
        
        if (interactor.interactorObject.transform.name == "Left Controller")
        {
            HandManager.Instance.OpenLeftHand();
        }
        else if (interactor.interactorObject.transform.name == "Right Controller")
        {
            HandManager.Instance.OpenRightHand();
        }
        
        
        if (interactorsSelecting.Count >= 1)
        {
            if (GameManager.Instance.currentState == GameManager.BoxState.InBox)
            {
                GameEvents.OnDroppedWeapon?.Invoke();
            }
            return;
        }
        
        SetParentToWorld();
        
        
        if (interactorsSelecting.Count == 0 && EnableOutlineOnDrop && Settings.Instance.toggleItemOutlines)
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
        if (isSelected && Settings.Instance.toggleItemOutlines)
        {
            outlineVisual.enabled = false;
            return;
        }
        
        if (outlineVisual == null) return;
        outlineVisual.enabled = state;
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
