using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Grenade : MonoBehaviour
{
    public Animator LHandAnimator;
    public Animator RHandAnimator;
    public GameObject explosion;
    public bool isGrabbed = false;
    public bool isTicked;
    public GameObject pin;
    public GameObject grenade;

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
        LHandAnimator.SetBool(1, false);
        isGrabbed = true;
        grenade.GetComponent<SphereCollider>().enabled = false;
        pin.GetComponent<XRGrabInteractable>().enabled = true;
    }

    public void Dropped()
    {
        isGrabbed = false;
        grenade.GetComponent<SphereCollider>().enabled = true;
        //pin.GetComponent<XRGrabInteractable>().enabled = false;
        if (isTicked)
        {
            Destroy(pin.GetComponent<HingeJoint>());
        }
    }

    public void Tick()
    {
        pin.transform.parent = transform.root;
        isTicked = true;
        StartCoroutine(BlowUp());
    }

    IEnumerator BlowUp()
    {
        yield return new WaitForSeconds(3f);
        Instantiate(explosion, grenade.transform.position, grenade.transform.rotation);
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}
