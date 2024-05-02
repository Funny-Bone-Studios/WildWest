using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class StartMenu : MonoBehaviour
{
    
    private Animator animator;
    private AudioSource audioSource;
    private static readonly int Fadeout = Animator.StringToHash("Fadeout");
    [SerializeField] private AudioClip startMenuMusic;
    [SerializeField] private Material skybox;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    
    }

    public void StartGame(int index)
    {
        
        animator.SetBool(Fadeout, true);
        StartCoroutine(LoadScene(index));
    }
    
    IEnumerator LoadScene(int index)
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(index);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    
    public void PlaySound()
    {
        audioSource.Play();
    }

    public void PlayStartMusic()
    {
        audioSource.clip = startMenuMusic;
        audioSource.Play();
        RenderSettings.skybox = skybox;
    }
}
