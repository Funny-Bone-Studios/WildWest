using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DebugTool : MonoBehaviour
{
    private XRIDefaultInputActions inputActions;

    private void Awake()
    {
        inputActions = new XRIDefaultInputActions();
        //inputActions.Debug.RestartLevel.performed += _ => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        //inputActions.Debug.KillAllEnemies.performed += KillAllEnemiesOnperformed;
    }

    private void KillAllEnemiesOnperformed(InputAction.CallbackContext obj)
    {
        var enemies = GameObject.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (var enemy in enemies)
        {
            enemy.StartCoroutine(enemy.Death());
        }
    }

    private void OnEnable()
    {
        inputActions.Debug.Enable();
    }

    private void OnDisable()
    {
        inputActions.Debug.Disable();
    }
}
