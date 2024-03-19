using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [SerializeField] private AudioClip startMusic;
    [SerializeField] private AudioClip gameMusic;
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        GameEvents.OnGameStart?.AddListener(PlayGameMusic);
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.clip = startMusic;
        audioSource.Play();
    }


    public void PlaySFX(AudioClip clip, Transform position)
    {
        AudioSource.PlayClipAtPoint(clip, position.position);
    }

    private void PlayGameMusic()
    {
        audioSource.Stop();
        audioSource.clip = gameMusic;
        audioSource.Play();
    }
}
