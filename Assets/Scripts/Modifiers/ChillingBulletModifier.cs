using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "ChillingBulletModifier", menuName = "ScriptableObjects/Modifiers/ChillingBulletModifier")]
public class ChillingBulletModifier : BaseModifierSO
{
    private float initialSpeed;
    [SerializeField] private float initialWalkAnimationSpeed;
    [SerializeField] private float initialAttackAnimationSpeed;
    [SerializeField] float chillSpeed;
    [SerializeField] private float chillAnimationSpeed;
    private float chillTime;
    private NavMeshAgent enemyNavMeshAgent;
    private Animator enemyAnimator;
    private static readonly int WalkSpeed = Animator.StringToHash("WalkSpeed");
    private static readonly int AttackSpeed = Animator.StringToHash("AttackSpeed");
    public override object CurrentValue => chillTime;

    public override void OnDisplay()
    {
        chillTime = GetRandomValue();
        modifierValueString = chillTime.ToString(CultureInfo.InvariantCulture);
    }

    public override void OnImpact(ModifierData data)
    {
        if (data.Col.TryGetComponent(typeof(Enemy), out var enemy))
        {
            enemyNavMeshAgent = enemy.GetComponent<NavMeshAgent>();
            enemyAnimator = enemy.GetComponentInChildren<Animator>();
            initialSpeed = enemyNavMeshAgent.speed;
            
            
            enemyNavMeshAgent.speed = chillSpeed;
            var walkMultiplier = initialWalkAnimationSpeed * (chillAnimationSpeed / initialWalkAnimationSpeed);
            var attackMultiplier = initialAttackAnimationSpeed * (chillAnimationSpeed / initialAttackAnimationSpeed);
            enemyAnimator.SetFloat(WalkSpeed, walkMultiplier);
            enemyAnimator.SetFloat(AttackSpeed, attackMultiplier);

            GameManager.Instance.CallDeferred(ResetSpeed());
        }
        
    }

    

    private IEnumerator ResetSpeed()
    {
        yield return new WaitForSeconds(chillTime);
        enemyNavMeshAgent.speed = initialSpeed;
        enemyAnimator.SetFloat(WalkSpeed, 1);
        enemyAnimator.SetFloat(AttackSpeed, 1);
    }
}
