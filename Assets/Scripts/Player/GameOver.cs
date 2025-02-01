using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    
    [SerializeField] private AudioClip loseMusic;
    
    private void Awake()
    {
        GameEvents.OnPlayerDied.AddListener(PlayerDeath);
    }

    private void OnDestroy()
    {
        GameEvents.OnPlayerDied.RemoveListener(PlayerDeath);
    }

    private void PlayerDeath()
    {
        ModifierGunManager.ResetWeaponEffects();
        ModifierGunManager._lastGunType = null;
        StartCoroutine(LoseGame());
    }
    
    private IEnumerator LoseGame()
    {
        GameManager.Instance.gameLost = true;
        AudioManager.Instance.PlaySFX(loseMusic, Player.Instance.transform, 0f, 1f);
        AudioManager.Instance.GetComponent<AudioSource>().enabled = false;
        yield return new WaitForSeconds(loseMusic.length);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
