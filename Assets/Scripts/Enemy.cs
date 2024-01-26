using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    [SerializeField] private int health = 3;
    [SerializeField] private bool isDead;



    public void TakeDamage(GameObject enemyInstance)
    {
        var normalDamage = 1;
        var critDamage = health;

        if (enemyInstance.CompareTag("Body") && !isDead)
        {
            health -= normalDamage;
            gameObject.GetComponent<AudioSource>().Play();
            SpawnManager.Instance.remainingEnemies--;
            SpawnManager.Instance.spawnedIn--;
            isDead = true;
            /*for (int i = 0; i < 20; i++)
            {
                gameObject.transform.root.Rotate(Vector3.left * 80 * Time.deltaTime);
            }*/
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
