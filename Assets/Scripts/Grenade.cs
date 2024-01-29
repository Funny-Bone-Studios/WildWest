using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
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
        if (!isTicked)
        {
            isTicked = true;
            StartCoroutine(BlowUp());
        }
    }

    IEnumerator BlowUp()
    {
        yield return new WaitForSeconds(3f);
        Instantiate(explosion, grenade.transform.position, grenade.transform.rotation);
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}
