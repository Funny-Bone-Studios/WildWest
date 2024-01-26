using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    public bool isGrabbed;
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
        if (!isTicked)
        {
            pin.transform.position = grenade.transform.position;
            pin.transform.localRotation = grenade.transform.localRotation;
        }
    }

    public void Grabbed()
    {
        isGrabbed = true;
        grenade.GetComponent<SphereCollider>().enabled = false;
    }

    public void Dropped()
    {
        isGrabbed = false;
        grenade.GetComponent<SphereCollider>().enabled = true;
    }

    public void Tick()
    {
        isTicked = true;
        //pin.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
    }
}
