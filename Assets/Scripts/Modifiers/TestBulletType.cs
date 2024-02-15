using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestBulletType : BaseBulletType
{
    public override void Effect(IDamageable damageable, Collider col, GameObject bulletRef)
    {
        var hits = Physics.RaycastAll(transform.position, transform.forward, 100f, LayerMask.GetMask("Enemy"));

        foreach (var hit in hits)
        {
            var hitDamageable = hit.collider.GetComponent<IDamageable>();
            hitDamageable?.ReceiveDamage(damage, col, bulletRef);
        }
    }
}
