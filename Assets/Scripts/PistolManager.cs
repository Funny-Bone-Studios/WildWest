using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PistolManager : MonoBehaviour
{
    private HandManager handManager;
    public GameObject bulletShootPos;
    public GameObject bullet;

    void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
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
    }

    public void Dropped()
    {

        ControlHands();
    }

    public void Shoot()
    {
        Vector3 spawnPos = bulletShootPos.transform.position;
        Quaternion spawnRot = bulletShootPos.gameObject.transform.rotation;
        var projectile = Instantiate(bullet, spawnPos, spawnRot);
        projectile.GetComponent<Rigidbody>().velocity = (bulletShootPos.transform.rotation * Vector3.down * 10f);
        projectile.GetComponent<Bullet>().GetGun(this);
    }

}
