using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDestroyTest : MonoBehaviour
{
    public bool destroyRobot;

    public GameObject animRobot;
    public GameObject ragRobot;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (destroyRobot == true)
        {
            animRobot.SetActive(false);
            ragRobot.SetActive(true);

            Debug.Log("YO DAVE THIS WORKS");
        }
    }
}
