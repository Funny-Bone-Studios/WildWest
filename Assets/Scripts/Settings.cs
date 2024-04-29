using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class Settings : MonoBehaviour
{
    public static Settings Instance { get; private set; }

    [SerializeField] private InputActionReference MenuButton;
    
    [SerializeField] private Slider mainVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    
    
    [SerializeField] private Slider vignetteScaleSlider;
    [SerializeField] private GameObject vignetteScaleLabel;
    [SerializeField] private TunnelingVignetteController vignette;
    
    [SerializeField] private GameObject[] pages;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button previousButton;
    
    [SerializeField] private AudioMixer masterAudioMixer;

    public bool toggleItemOutlines { get; private set; } = true;
    public bool toggleAnimalOutlines { get; private set; } = true;
    public bool toggleEnemyOutlines { get; private set; } = true;
    
    private int pageIndex = 1;
    
    private void Awake()
    {
        MenuButton.action.performed += OnMenuPress;
        
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        }
    }
    
    private void Start()
    {
        //volumeSlider.value = AudioListener.volume;
        vignetteScaleSlider.value = vignette.defaultParameters.apertureSize;
        gameObject.SetActive(false);
    }
    
    private void OnMenuPress(InputAction.CallbackContext context)
    {
        Time.timeScale = gameObject.activeSelf ? 1 : 0;
        SetMenuPositionAndRotation();
    }

    private void SetMenuPositionAndRotation()
    {
        gameObject.SetActive(!gameObject.activeSelf);
        
        if (!gameObject.activeSelf || Camera.main == null) return;
        
        var cameraTransform = Camera.main.transform;
        var cameraRotation = cameraTransform.rotation;
        
        var settingsOffset = transform.parent;
        var settingsOffsetTransform = settingsOffset.transform;

        cameraRotation.z = 0f;
        cameraRotation.x = 0f;
        
        settingsOffsetTransform.position = cameraTransform.position;
        settingsOffsetTransform.rotation = cameraRotation;
    }
    
    public void NextPage()
    {
        pages[pageIndex - 1].SetActive(false);

        pageIndex++;
        pageIndex = Mathf.Clamp(pageIndex, 1, pages.Length);
        
        pages[pageIndex - 1].SetActive(true);

        nextButton.interactable = pageIndex != pages.Length;
        previousButton.interactable = pageIndex != 1;
    }

    public void PreviousPage()
    {
        pages[pageIndex - 1].SetActive(false);

        pageIndex--;
        pageIndex = Mathf.Clamp(pageIndex, 1, pages.Length);
        
        pages[pageIndex - 1].SetActive(true);

        nextButton.interactable = pageIndex != pages.Length;
        previousButton.interactable = pageIndex != 1;
    }
    
    public void AdjustVignetteAperture()
    {
        vignette.defaultParameters.apertureSize = vignetteScaleSlider.value;
    }
    
    public void AdjustMainVolume()
    {
        var volumeInDecibels = 20.0f * Mathf.Log10(mainVolumeSlider.value);
        masterAudioMixer.SetFloat("masterVolume", mainVolumeSlider.value);
    }

    public void AdjustMusicVolume()
    {
        var volumeInDecibels = 20.0f * Mathf.Log10(musicVolumeSlider.value);
        masterAudioMixer.SetFloat("musicVolume", musicVolumeSlider.value);
    }
    
    public void AdjustSfxVolume()
    {
        var volumeInDecibels = 20.0f * Mathf.Log10(sfxVolumeSlider.value);
        masterAudioMixer.SetFloat("sfxVolume", sfxVolumeSlider.value);
    }
    
    public void ToggleMovementVignette()
    {
        vignette.locomotionVignetteProviders[1].enabled = !vignette.locomotionVignetteProviders[1].enabled;
        
        if (vignette.locomotionVignetteProviders[1].enabled)
        {
            vignetteScaleSlider.gameObject.SetActive(true);
            vignetteScaleLabel.SetActive(true);
        }
        else
        {
            vignetteScaleSlider.gameObject.SetActive(false);
            vignetteScaleLabel.SetActive(false);
        }
    }
    
    public void ToggleTurningVignette()
    {
        vignette.locomotionVignetteProviders[0].enabled = !vignette.locomotionVignetteProviders[0].enabled;
        
        if (vignette.locomotionVignetteProviders[0].enabled)
        {
            vignetteScaleSlider.gameObject.SetActive(true);
            vignetteScaleLabel.SetActive(true);
        }
        else
        {
            vignetteScaleSlider.gameObject.SetActive(false);
            vignetteScaleLabel.SetActive(false);
        }
    }

    public void ToggleEnemyOutlines(Toggle toggle)
    {
        toggleEnemyOutlines = toggle.isOn;
        GameEvents.OnEnemyOutlinesChanged?.Invoke(toggleEnemyOutlines);
    }
    
    public void ToggleAnimalOutlines(Toggle toggle)
    {
        toggleAnimalOutlines = toggle.isOn;
        GameEvents.OnAnimalOutlinesChanged?.Invoke(toggleAnimalOutlines);
        
    }
    
    public void ToggleItemOutlines(Toggle toggle)
    {
        toggleItemOutlines = toggle.isOn;
        GameEvents.OnItemOutlinesChanged?.Invoke(toggleItemOutlines);
        //Debug.Log(toggleItemOutlines);
        
    }
    
    public void ExitGame()
    {
        Application.Quit();
    }
}
