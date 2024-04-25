using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio; // Required for AudioMixerGroup

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [SerializeField] private AudioClip startMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private AudioClip transitionMusic;
    
    private AudioSource audioSource;
    private float sfxCooldown;
    private Dictionary<AudioClip, float> lastSFXTime = new Dictionary<AudioClip, float>();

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
        
        GameEvents.OnGameStart.AddListener((_) => {PlayGameMusic();});
    }

    private void OnDestroy()
    {
        GameEvents.OnGameStart.RemoveListener((_) => {PlayGameMusic();});
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.clip = startMusic;
        audioSource.Play();
    }


    public void PlaySFX(AudioClip clip, Transform clipTransform, float cooldown = 0f, float volume = 1f)
    {
        if (lastSFXTime.ContainsKey(clip) && Time.time - lastSFXTime[clip] < cooldown)
        {
            return;
        }

        AudioSource.PlayClipAtPoint(clip, clipTransform.position, volume);
        lastSFXTime[clip] = Time.time;
        sfxCooldown = cooldown;
    }
    
    public void PlaySFX(AudioClip clip, Transform clipTransform, AudioMixerGroup mixerGroup, float cooldown = 0f, float volume = 1f, float pitch = 1f)    {
        if (lastSFXTime.ContainsKey(clip) && Time.time - lastSFXTime[clip] < cooldown)
        {
            return;
        }

        // Create a new GameObject and attach an AudioSource to it.
        var audioSourceGameObject = new GameObject("TempAudio")
        {
            transform =
            {
                position = clipTransform.position
            }
        };
        var audioSourceInstance = audioSourceGameObject.AddComponent<AudioSource>();
        // Set the AudioClip and pitch, and play the sound.
        audioSourceInstance.clip = clip;
        audioSourceInstance.pitch = pitch;
        audioSourceInstance.volume = volume;
        audioSourceInstance.outputAudioMixerGroup = mixerGroup;
        audioSourceInstance.Play();

        // Adjust the destruction time based on the pitch.
        var adjustedClipLength = clip.length / pitch;

        // Destroy the GameObject after the adjusted clip length.
        Destroy(audioSourceGameObject, adjustedClipLength);

        lastSFXTime[clip] = Time.time; // Correct assignment
        sfxCooldown = cooldown;
    }

    private void PlayGameMusic()
    {
        // stop ambient music
        audioSource.Stop();
        
        audioSource.clip = transitionMusic;
        audioSource.loop = false;
        audioSource.Play();

        StartCoroutine(WaitForTransition());
    }

    IEnumerator WaitForTransition()
    {
        yield return new WaitUntil(() => audioSource.time >= audioSource.clip.length - 0.65f);
        audioSource.clip = gameMusic;
        audioSource.loop = true;
        audioSource.Play();
    }
}
