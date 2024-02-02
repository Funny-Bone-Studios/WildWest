using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR;

public class Grenade : MonoBehaviour
{
    public Animator LHandAnimator;
    public Animator RHandAnimator;
    public GameObject explosion;
    public bool isGrabbed = false;
    public bool isTicked;
    public GameObject pin;
   // private Vector3 

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Grabbed()
    {
        //LHandAnimator.SetBool("isGrabbed", true);
        isGrabbed = true;
        pin.GetComponent<SphereCollider>().enabled = true;
        GetComponent<SphereCollider>().enabled = false;
        //pin.GetComponent<XRGrabInteractable>().enabled = true;
        //pin.GetComponent<XRGrabInteractable>().interactionLayers = InteractionLayerMask.GetMask("Pin");
    }

    public void Dropped()
    {
        GetComponent<SphereCollider>().enabled = true;
        pin.GetComponent<SphereCollider>().enabled = false;
        //LHandAnimator.SetBool("isGrabbed", true);
        isGrabbed = false;
        //pin.GetComponent<XRGrabInteractable>().enabled = false;
        //grenade.GetComponent<SphereCollider>().enabled = true;
        //pin.GetComponent<XRGrabInteractable>().interactionLayers = InteractionLayerMask.GetMask("Nothing");
        //GetComponent<XRGrabInteractable>().interactionLayers = InteractionLayerMask.GetMask("Default");
        if (isTicked)
        {
            StartCoroutine(WaitToParent());
        }
    }

    public void Tick()
    {
        Destroy(pin.GetComponent<HingeJoint>());
        isTicked = true;
        StartCoroutine(BlowUp());
    }

    IEnumerator BlowUp()
    {
        yield return new WaitForSeconds(3f);
        Instantiate(explosion, transform.position, transform.rotation);
        explosion.GetComponent<ExplosionLaunch>().explode = true;
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<SphereCollider>().enabled = false;
        yield return new WaitForSeconds(3f);
        pin.transform.parent = gameObject.transform;
        Destroy(gameObject);
    }

    IEnumerator WaitToParent()
    {
        //pin.GetComponent<XRGrabInteractable>().enabled = false;
        yield return new WaitForSeconds(0.1f);
        pin.transform.parent = null;
    }
}
