using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR;

public class Grenade : MonoBehaviour
{
    private HandManager handManager;
    public Animator LHandAnimator;
    public Animator RHandAnimator;
    public GameObject explosion;
    public bool isTicked;
    public GameObject pin;

    // Start is called before the first frame update
    void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Grabbed()
    {
        foreach (Transform child in transform)
        {
            if (child.name == "[Right Controller] Dynamic Attach")
            {
                handManager.CloseRight();
            }
            else if (child.name == "[Left Controller] Dynamic Attach")
            {
                handManager.CloseLeft();
            }
        }

       
        pin.GetComponent<SphereCollider>().enabled = true;
        GetComponent<SphereCollider>().enabled = false;
    }

    public void Dropped()
    {
        /*foreach (Transform child in transform)
        {
            /*if (child.name != "[Left Controller] Dynamic Attach" && child.name != "[Right Controller] Dynamic Attach")
            {
                handManager.isUsingLeft = false;
                handManager.isUsingRight = false;
            }
        }*/

        foreach (Transform child in transform)
        {
            if (child.name == "[Right Controller] Dynamic Attach")
            {
                //handManager.isUsingRight = true;
                handManager.OpenRight();
            }
            else if (child.name == "[Left Controller] Dynamic Attach")
            {
                //handManager.isUsingLeft = true;
                handManager.OpenLeft();
            }
        }

        GetComponent<SphereCollider>().enabled = true;
        pin.GetComponent<SphereCollider>().enabled = false;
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
        yield return new WaitForSeconds(0.1f);
        pin.transform.parent = null;
    }
}
