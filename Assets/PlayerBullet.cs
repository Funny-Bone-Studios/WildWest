using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBullet : BaseBullet
{
    protected override void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody>() == null) return;
        
        base.OnTriggerEnter(collision);
        collision.gameObject.GetComponent<Rigidbody>().AddExplosionForce(3, collision.transform.position, 5, 0.3f, ForceMode.Impulse);
    }
}
