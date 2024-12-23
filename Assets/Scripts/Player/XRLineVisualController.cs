using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;

public class XRLineVisualController : MonoBehaviour
{
    [SerializeField] private LayerMask weaponLayer;
    [SerializeField] private float searchRadius = 2f;
    [SerializeField] private float rayDistance = 8f;
    [SerializeField] private XRInteractorLineVisual lineVisual;
    
    private bool isUsingUI = false;

    private void FixedUpdate()
    {
        // The line visual sphere check breaks when interacting with UI elements so we temporarily disable it and fall back on the unity event system
        if (isUsingUI) return;
        
        // Cast a ray from the controller's position in the forward direction
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hit, rayDistance))
        {
            // Perform a sphere check around the raycast hit position
            bool weaponInArea = Physics.CheckSphere(hit.point, searchRadius, weaponLayer, QueryTriggerInteraction.Collide);

            // Enable or disable the line visual based on the sphere check
            lineVisual.enabled = weaponInArea;
        }
        else
        {
            // Disable the line visual if no raycast hit occurs
            lineVisual.enabled = false;
        }
    }
    
    public void SetUsingUI(bool value)
    {
        isUsingUI = value;
    }
    
    private void OnDrawGizmos()
    {
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hit, rayDistance))
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(hit.point, searchRadius);
        }
    }

}

