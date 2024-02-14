using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PistolManager : MonoBehaviour
{
    private HandManager handManager;
    public GameObject bulletShootPos;
    public GameObject bullet;
    public BaseBulletType CurrentBulletType;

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
        var spawnPos = bulletShootPos.transform.position;
        var spawnRot = bulletShootPos.gameObject.transform.rotation;
        var projectile = Instantiate(bullet, spawnPos, spawnRot);
        var bulletRef = projectile.GetComponent<Bullet>();
        
        projectile.GetComponent<Rigidbody>().velocity = (bulletShootPos.transform.rotation * Vector3.down * 10f);
        //bulletRef.SetGun(this);
        bulletRef.SetBulletType(CurrentBulletType);
    }
    
    public void SetBulletType(BaseBulletType bulletType)
    {
        CurrentBulletType = bulletType;
    }

}
