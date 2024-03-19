using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class AutoScaler : MonoBehaviour
{
   public float PlayerHeight { get; set; }
   
   // the value that represents the default height of the player in the scene view.
   // Changing this value will change the value that the slider needs to be set to in order to match the height in the scene view
   [field: SerializeField] public float referenceHeight { get; private set; } = 1.5f;
   [field: SerializeField] public float minPlayerHeight { get; private set; } = 1;
   [field: SerializeField] public float maxPlayerHeight { get; private set; } = 2;
   

   private void Start()
   {
      StartCoroutine(DelayedResize());
   }
   
   private IEnumerator DelayedResize()
   {
      yield return new WaitForSeconds(1);
      Resize();
   }
   
   public void Resize()
   {
      Vector3 initialPosition = transform.position;
      
      // Calculate the scale factor
      float scale = PlayerHeight / referenceHeight;

      // Reset the object's local scale to 1 to avoid compounding the scale factor
      transform.localScale = Vector3.one;

      // Apply the scale factor to the object's local scale
      transform.localScale = Vector3.one * scale;

      transform.position = initialPosition;
   }
}
