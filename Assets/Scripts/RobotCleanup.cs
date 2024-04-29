using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotCleanup : MonoBehaviour
{
    private void Awake()
    {
        GameEvents.RobotCleanup.AddListener(() => { Destroy(gameObject);});
    }

    private void OnDisable()
    {
        GameEvents.RobotCleanup.RemoveListener(() => { Destroy(gameObject);});
    }
}
