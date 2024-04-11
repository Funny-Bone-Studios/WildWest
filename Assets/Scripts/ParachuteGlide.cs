using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;

public class ParachuteGlide : MonoBehaviour
{
    public GameObject canopy;
    public GameObject itemContainer;
    
    [SerializeField] private GameObject parachute;
    [SerializeField] private GameObject jetpack;
    [SerializeField] private float fallSpeed;
    
    private bool isFalling = true;
    private bool isFlyingAway;
    private bool itemGrabbed;
    
    private static bool HasNoChildren(GameObject gameObject)
    {
        return gameObject.transform.childCount == 0;
    }
    
    private void Awake()
    {
        GameEvents.OnNextWave?.AddListener(FlyAway);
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

        
        if (itemContainer == null) return;
        if (!HasNoChildren(itemContainer) || itemGrabbed) return;

        Destroy(itemContainer);
        itemGrabbed = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isFalling = false;
            Destroy(parachute);
        }
    }

    private void FlyAway()
    {
        fallSpeed = 7f;
        isFlyingAway = true;
        jetpack.SetActive(true);
        StartCoroutine(CleanUp());
    }

    private IEnumerator CleanUp()
    {
        yield return new WaitForSeconds(10f);
        Destroy(gameObject);
    }
}
