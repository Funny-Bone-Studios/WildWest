using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Grenade : MonoBehaviour
{
    public Animator LHandAnimator;
    public Animator RHandAnimator; 
    public GameObject Explosion; 
    public bool IsTicked; 
    public GameObject Pin;

    private HandManager handManager;
    private MeshRenderer meshRend;
    private SphereCollider sphereCol;
    private SphereCollider pinSphereCol;
    private HingeJoint pinHinge;


    private void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
        meshRend = GetComponent<MeshRenderer>();
        sphereCol = GetComponent<SphereCollider>();
        pinSphereCol = Pin.GetComponent<SphereCollider>();
        pinHinge = Pin.GetComponent<HingeJoint>();
    }

    private void ControlHands()
    {
        foreach (Transform child in transform)
        {
            switch (child.name)
            {
                case "[Right Controller] Dynamic Attach":
                    handManager.CloseRight();
                    break;
                case "[Left Controller] Dynamic Attach":
                    handManager.CloseLeft();
                    break;
            }
        }
    }

    public void Grabbed()
    {
        ControlHands();
        //pinSphereCol.enabled = true;
        //sphereCol.enabled = false;
    }

    public void Dropped()
    {
        ControlHands();
        //pinSphereCol.enabled = false;
        //sphereCol.enabled = true;
    }

    public void Tick()
    {
        ControlHands();
        //Destroy(pinHinge);
        IsTicked = true;
        StartCoroutine(BlowUp());
    }

    private void Update()
    {
        float delay = 0.5f;
        
        if (!(Time.time > delay)) return;
        
        delay = Time.time + delay;
    }

    private IEnumerator BlowUp()
    {
        Material originalMaterial = meshRend.material;
        Material redMaterial = new Material(originalMaterial);
        redMaterial.color = Color.red;

        float initialTime = 5f;
        float time = initialTime;
        float decrement = initialTime / 100; // This will make the time decrease by 1% each iteration

        while (time > 0)
        {
            // Start flashing the material
            StartCoroutine(FlashMaterial(originalMaterial, redMaterial));

            yield return new WaitForSeconds(time);
            time -= decrement;
        }

        yield return new WaitForSeconds(3f);
        var grenadeTransform = transform;
        Instantiate(Explosion, grenadeTransform.position, grenadeTransform.rotation);
        meshRend.enabled = false;
        sphereCol.enabled = false;
        yield return new WaitForSeconds(3f);
        var grenade = gameObject;
        Destroy(grenade);
    }

    private IEnumerator FlashMaterial(Material originalMaterial, Material redMaterial)
    {
        float duration = 0.5f; // Duration of one flash
        float lerpTime = 0;

        while (lerpTime < duration)
        {
            // Lerp from original color to red
            meshRend.material.Lerp(originalMaterial, redMaterial, lerpTime / duration);
            lerpTime += Time.deltaTime;
            yield return null;
        }

        lerpTime = 0;

        while (lerpTime < duration)
        {
            // Lerp from red back to original color
            meshRend.material.Lerp(redMaterial, originalMaterial, lerpTime / duration);
            lerpTime += Time.deltaTime;
            yield return null;
        }
    }
    
}
