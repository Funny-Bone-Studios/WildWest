using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestBulletType : BaseBulletType
{
    public override void OnImpact(ModifierData data)
    {
        var hits = Physics.RaycastAll(transform.position, transform.forward, 100f, LayerMask.GetMask("Enemy"));

        foreach (var hit in hits)
        {
            var hitDamageable = hit.collider.GetComponent<IDamageable>();
            hitDamageable?.ReceiveDamage(data.CurrentGun.damage, data.Col, data.BulletRef);
        }
    }
}
