using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoScaler : MonoBehaviour
{
   [SerializeField] private float defaultHeight = 1.8f;
   private XRIDefaultInputActions inputActions;
   
   private Camera mainCamera;

   private void Awake()
   {
      mainCamera = Camera.main;
      inputActions = new XRIDefaultInputActions();
      inputActions.Debug.Rescale.performed += _ => Resize();
   }
   private void Resize()
   {
      // Get the player's standing height
      var playerStandingHeight = 1.8f; // Replace this with the actual standing height of the player

      // Calculate the scale factor
      var scale = playerStandingHeight / defaultHeight;

      // Reset the object's local scale to 1 to avoid compounding the scale factor
      transform.localScale = Vector3.one;

      // Apply the scale factor to the object's local scale
      transform.localScale = Vector3.one * scale;
   }

   private void Start()
   {
      StartCoroutine(DelayedResize());
   }
   
   private IEnumerator DelayedResize()
   {
      yield return new WaitForSeconds(1);
      Resize();
   }
   
   private void OnEnable()
   {
      inputActions.Debug.Enable();
   }

   private void OnDisable()
   {
      inputActions.Debug.Disable();
   }
}
