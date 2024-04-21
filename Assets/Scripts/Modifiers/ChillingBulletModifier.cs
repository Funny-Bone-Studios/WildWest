using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "ChillingBulletModifier", menuName = "ScriptableObjects/Modifiers/ChillingBulletModifier")]
public class ChillingBulletModifier : BaseModifierSO
{
    [SerializeField] private float initialWalkAnimationSpeed;
    [SerializeField] private float initialAttackAnimationSpeed;
    [SerializeField] float chillSpeed;
    [SerializeField] private float chillAnimationSpeed;
    private float chillTime;
    private readonly float enemySpeed = 2.8f;
    private NavMeshAgent enemyNavMeshAgent;
    private Animator enemyAnimator;
    private static readonly int WalkSpeed = Animator.StringToHash("WalkSpeed");
    private static readonly int AttackSpeed = Animator.StringToHash("AttackSpeed");
    private Dictionary<Enemy, Coroutine> enemyCoroutines = new Dictionary<Enemy, Coroutine>();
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
        
        enemyNavMeshAgent.speed = chillSpeed;
        var walkMultiplier = chillAnimationSpeed / initialWalkAnimationSpeed;
        var attackMultiplier = chillAnimationSpeed / initialAttackAnimationSpeed;
        enemyAnimator.SetFloat(WalkSpeed, walkMultiplier);
        enemyAnimator.SetFloat(AttackSpeed, attackMultiplier);

        // If a coroutine is already running for this enemy, stop it
        if (enemyCoroutines.ContainsKey(enemyRef) && enemyCoroutines[enemyRef] != null)
        {
            CoroutineRunner.Instance.StopCoroutine(enemyCoroutines[enemyRef]);
        }

        // Start a new coroutine for this enemy and store it in the dictionary
        enemyCoroutines[enemyRef] = CoroutineRunner.Instance.StartCoroutine(ResetSpeed(enemyNavMeshAgent, 
            enemyAnimator, enemyRef));
    }

    

    private IEnumerator ResetSpeed(NavMeshAgent agent, Animator animator, Enemy enemy)
    {
        yield return new WaitForSeconds(chillTime);
        agent.speed = enemySpeed;
        animator.SetFloat(WalkSpeed, 1);
        animator.SetFloat(AttackSpeed, 1);

        // Remove the coroutine from the dictionary when it's done
        if (enemyCoroutines.ContainsKey(enemy))
        {
            enemyCoroutines.Remove(enemy);
        }
    }
}
