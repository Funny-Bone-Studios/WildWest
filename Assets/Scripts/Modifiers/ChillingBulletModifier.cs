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
    private Coroutine resetSpeedCoroutine;
    public override object CurrentValue
    {
        get => chillTime;
    }

    public override void OnDisplay()
    {
        chillTime = GetRandomValue();
        modifierValueString = chillTime.ToString(CultureInfo.InvariantCulture);
    }

    public override void OnImpact(ModifierData data)
    {
        if (!data.Col.TryGetComponent(typeof(Enemy), out var enemy)) return;

        var enemyRef = (Enemy) enemy;
        enemyNavMeshAgent = enemy.GetComponent<NavMeshAgent>();
        enemyAnimator = enemy.GetComponentInChildren<Animator>();
        // Only set initialSpeed if it hasn't been set before
        if (Math.Abs(initialSpeed) < 0.01f)
        {
            initialSpeed = enemyNavMeshAgent.speed;
        }
        enemyNavMeshAgent.speed = chillSpeed;
        var walkMultiplier = chillAnimationSpeed / initialWalkAnimationSpeed;
        var attackMultiplier = chillAnimationSpeed / initialAttackAnimationSpeed;
        enemyAnimator.SetFloat(WalkSpeed, walkMultiplier);
        enemyAnimator.SetFloat(AttackSpeed, attackMultiplier);

        resetSpeedCoroutine = enemyRef.StartCoroutine(ResetSpeed());
    }

    

    private IEnumerator ResetSpeed()
    {
        yield return new WaitForSeconds(chillTime);
        enemyNavMeshAgent.speed = initialSpeed;
        enemyAnimator.SetFloat(WalkSpeed, 1);
        enemyAnimator.SetFloat(AttackSpeed, 1);
    }
}
