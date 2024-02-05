using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    public Animator LHandAnimator;
    public Animator RHandAnimator;
    public GameObject explosion;
    public bool isTicked;
    public GameObject pin;

    private HandManager handManager;
    private MeshRenderer meshRend;
    private SphereCollider sphereCol;
    private SphereCollider pinSphereCol;
    private HingeJoint pinHinge;


    void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
        meshRend = GetComponent<MeshRenderer>();
        sphereCol = GetComponent<SphereCollider>();
        pinSphereCol = pin.GetComponent<SphereCollider>();
        pinHinge = pin.GetComponent<HingeJoint>();
    }

    private void ControlHands()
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
    }

    public void Grabbed()
    {
        ControlHands();
        pinSphereCol.enabled = true;
        sphereCol.enabled = false;
    }

    public void Dropped()
    {
        ControlHands();
        sphereCol.enabled = true;
        pinSphereCol.enabled = false;
        if (isTicked)
        {
            StartCoroutine(WaitToParent());
        }
    }

    public void Tick()
    {
        ControlHands();
        Destroy(pinHinge);
        isTicked = true;
        StartCoroutine(BlowUp());
    }

    IEnumerator BlowUp()
    {
        yield return new WaitForSeconds(3f);
        Instantiate(explosion, transform.position, transform.rotation);
        meshRend.enabled = false;
        sphereCol.enabled = false;
        yield return new WaitForSeconds(3f);
        pin.transform.parent = gameObject.transform;
        Destroy(gameObject);
    }

    IEnumerator WaitToParent()
    {
        yield return new WaitForSeconds(0.3f);
        pin.transform.parent = null;
    }
}
