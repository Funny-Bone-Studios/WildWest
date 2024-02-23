using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ChillingBulletModifier : BaseWeaponModifier
{
    private float initialSpeed;
    [SerializeField] float chillSpeed;
    [SerializeField] float chillTime;
    
    public override void OnImpact(ModifierData data)
    {
        base.OnImpact(data);
        if (data.Col.TryGetComponent(typeof(Enemy), out var enemy))
        {
            initialSpeed = enemy.GetComponent<NavMeshAgent>().speed;
            enemy.GetComponent<NavMeshAgent>().speed = chillSpeed;
            StartCoroutine(ResetSpeed(enemy.GetComponent<Enemy>()));
        }
        
    }
    
    private IEnumerator ResetSpeed(Enemy enemy)
    {
        yield return new WaitForSeconds(3);
        enemy.GetComponent<NavMeshAgent>().speed = initialSpeed;
    }
}
