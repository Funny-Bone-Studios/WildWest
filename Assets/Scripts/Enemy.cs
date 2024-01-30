using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private GameObject player;
    public AudioClip[] deathSounds;
    [SerializeField] private int health = 3;
    [SerializeField] private bool isDead;

    void Start()
    {
        player = GameObject.Find("Player");
    }

    void Update()
    {
        if (!isDead)
        {
            Vector3 lookDirection = (player.transform.position - transform.root.transform.position).normalized;
            lookDirection.y = 0;
            transform.root.transform.rotation = Quaternion.LookRotation(lookDirection);
            transform.root.transform.position = Vector3.MoveTowards(transform.root.transform.position, player.transform.position, 5 * Time.deltaTime);
        }
    }


    public void TakeDamage(GameObject enemyInstance)
    {
        var normalDamage = 1;
        var critDamage = health;

        if (enemyInstance.CompareTag("Body") && !isDead)
        {
            health -= normalDamage;
            gameObject.GetComponent<AudioSource>().PlayOneShot(deathSounds[UnityEngine.Random.Range(0, deathSounds.Length)]);
            SpawnManager.Instance.remainingEnemies--;
            SpawnManager.Instance.spawnedIn--;
            isDead = true;
            StartCoroutine(Death());
            //Debug.Log(health);
        }
        else if (enemyInstance.CompareTag("CritPoint") && !isDead)
        {
            health -= critDamage;
        }
    }

    IEnumerator Death()
    {
        yield return new WaitForSeconds(4);
        Destroy(transform.root.gameObject);
    }

}
