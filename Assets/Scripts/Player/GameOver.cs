using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    private void Awake()
    {
        GameEvents.OnPlayerDied.AddListener(PlayerDeath);
    }

    private void OnDestroy()
    {
        GameEvents.OnPlayerDied.RemoveListener(PlayerDeath);
    }

    private static void PlayerDeath()
    {
        BaseGunManager.ResetWeaponEffects();
        BaseGunManager._lastGunType = null;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
