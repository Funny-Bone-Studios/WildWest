using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;

public class ParachuteGlide : MonoBehaviour
{
    [SerializeField] private float fallSpeed;
    [SerializeField] private GameObject itemHolder;
    
    private bool isFalling = true;
    private bool isFlyingAway;
    private bool itemGrabbed;
    
    private static bool HasNoChildren(GameObject gameObject)
    {
        return gameObject.transform.childCount == 0;
    }

    private void Update()
    {
        if (isFalling)
        {
            transform.Translate(0, -fallSpeed * Time.deltaTime, 0);
        }
        else if (isFlyingAway)
        {
            transform.Translate(0, fallSpeed * Time.deltaTime, 0);
        }

        
        if (itemHolder == null) return;
        if (!HasNoChildren(itemHolder) || itemGrabbed) return;

        Destroy(itemHolder);
        itemGrabbed = true;
        StartCoroutine(FlyAway());
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isFalling = false;
        }
    }

    private IEnumerator FlyAway()
    {
        yield return new WaitForSeconds(2f);
        fallSpeed = 7f;
        isFlyingAway = true;
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }
}
