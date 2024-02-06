using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRGrabVelocityTracked : XRGrabInteractable
{
    private Vector3 originalScale;  // Store the original scale
    private GameObject axe;
    [SerializeField] private GameObject axePrefab;
    private Vector3 prevAxePosition;
    private Quaternion prevAxeRotation;

    private void Start()
    {
        originalScale = transform.localScale;  // Store the original scale before detaching
        axe = gameObject;
    }


    protected override void OnSelectEntered(SelectEnterEventArgs interactor)
    {
        //transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);  // Reset the local scale
        SetParentToXRRig();
        base.OnSelectEntered(interactor);
    }

    protected override void OnSelectExited(SelectExitEventArgs interactor)
    {
        SetParentToWorld();
        prevAxePosition = gameObject.transform.position;
        prevAxeRotation = gameObject.transform.rotation;
        base.OnSelectExited(interactor);
        Instantiate(axePrefab, prevAxePosition, prevAxeRotation);
        Destroy(gameObject);
        //transform.localScale = originalScale + new Vector3(1,1,1);  // Reset the local scale
    }

    public void SetParentToXRRig()
    {
        transform.SetParent(interactorsSelecting[0].transform);
        //selectingInteractor.transform.localScale = Vector3.one;
    }

    public void SetParentToWorld()
    {
        transform.SetParent(null);
    }
}
