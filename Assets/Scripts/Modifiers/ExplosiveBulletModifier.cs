 using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "ExplosiveBulletModifier", menuName = "ScriptableObjects/Modifiers/ExplosiveBulletModifier")]
public class ExplosiveBulletModifier : BaseModifierSO
{

    private float explosionForce;
    private readonly Dictionary<Enemy, Vector3> initialPositions = new Dictionary<Enemy, Vector3>();
    private readonly Dictionary<Enemy, Quaternion> initialRotations = new Dictionary<Enemy, Quaternion>();

    public override void OnDisplay()
    {
        explosionForce = GetRandomValue();
        modifierValueString = explosionForce.ToString(CultureInfo.InvariantCulture);
    }


    public override void OnImpact(ModifierData data)
    {
        
        if (!data.Col.TryGetComponent<Enemy>(out var enemyComponent)) return;

        var enemyRb = enemyComponent.GetComponent<Rigidbody>();
        var enemyNavMeshAgent = enemyComponent.GetComponent<NavMeshAgent>();
        enemyNavMeshAgent.enabled = false;
        enemyRb.isKinematic = false;
        enemyRb.AddExplosionForce(explosionForce, data.Col.transform.position, 0.5f, 0.5f, ForceMode.Impulse);

        // Check if the enemy is already in the dictionaries
        if (initialPositions.ContainsKey(enemyComponent) || initialRotations.ContainsKey(enemyComponent)) return;

        // Store initial position and rotation
        initialPositions[enemyComponent] = enemyComponent.transform.position;
        initialRotations[enemyComponent] = enemyComponent.transform.rotation;
        
        CoroutineRunner.Instance.StartCoroutine(ResetEnemy(enemyComponent));
    }

    IEnumerator ResetEnemy(Enemy enemy)
    {
        yield return new WaitForSeconds(5f);
        
        if (!initialPositions.ContainsKey(enemy) || !initialRotations.ContainsKey(enemy)) yield break;

        var enemyRb = enemy.GetComponent<Rigidbody>();
        var enemyNavMeshAgent = enemy.GetComponent<NavMeshAgent>();

        // Reset position, rotation and re-enable NavMeshAgent
        enemy.transform.position = initialPositions[enemy];
        enemy.transform.rotation = initialRotations[enemy];
        enemyRb.isKinematic = true;
        enemyNavMeshAgent.enabled = true;

        // Remove the enemy from the dictionaries
        initialPositions.Remove(enemy);
        initialRotations.Remove(enemy);
    }
}
