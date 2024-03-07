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
        pinSphereCol.enabled = true;
        sphereCol.enabled = false;
    }

    public void Dropped()
    {
        ControlHands();
        pinSphereCol.enabled = false;
        sphereCol.enabled = true;
    }

    public void Tick()
    {
        ControlHands();
        Destroy(pinHinge);
        IsTicked = true;
        StartCoroutine(BlowUp());
    }

    private IEnumerator BlowUp()
    {
        yield return new WaitForSeconds(3f);
        var grenadeTransform = transform;
        Instantiate(Explosion, grenadeTransform.position, grenadeTransform.rotation);
        meshRend.enabled = false;
        sphereCol.enabled = false;
        yield return new WaitForSeconds(3f);
        var grenade = gameObject;
        Pin.transform.parent = grenade.transform;
        Destroy(grenade);
    }
}
