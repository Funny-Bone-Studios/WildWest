using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public class Settings : MonoBehaviour
{
    public static Settings Instance { get; private set; }

    [SerializeField] private InputActionReference MenuButton;
    
    [SerializeField] private GameObject[] controllers;
    
    [SerializeField] private Slider mainVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    
    [SerializeField] private Slider vignetteScaleSlider;
    [SerializeField] private GameObject vignetteScaleLabel;
    [SerializeField] private TunnelingVignetteController vignette;
    [SerializeField] private Toggle toggleMovementVignetteToggle;
    [SerializeField] private Toggle toggleTurningVignetteToggle;
    
    [SerializeField] private Toggle toggleEnemyOutlinesToggle;
    [SerializeField] private Toggle toggleAnimalOutlinesToggle;
    [SerializeField] private Toggle toggleItemOutlinesToggle;

    [SerializeField] private Toggle grabModeButton;
    [SerializeField] private GameObject grabModeLabel;
    
    [SerializeField] private GameObject[] pages;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button previousButton;
    
    [SerializeField] private AudioMixer masterAudioMixer;
    
    [SerializeField] private GameObject playerScaler;

    public bool isPaused;
    
    public bool toggleItemOutlines { get; private set; } = true;
    public bool toggleAnimalOutlines { get; private set; } = true;
    public bool toggleEnemyOutlines { get; private set; } = true;

    public bool grabModeToggle { get; private set; }
    
    private int pageIndex = 1;
    
    private float initialMoveSpeed;
    private float initialTurnSpeed;

    private float mainVolumeValue;
    private float musicVolumeValue;
    private float sfxVolumeValue;

    
    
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
        
        initialMoveSpeed = Player.Instance.GetComponent<ActionBasedContinuousMoveProvider>().moveSpeed;
        initialTurnSpeed = Player.Instance.GetComponent<ActionBasedContinuousTurnProvider>().turnSpeed;
        
        LoadSettings();
        gameObject.SetActive(false);
    }
    
    private void OnMenuPress(InputAction.CallbackContext context)
    {
        isPaused = !isPaused;
        SetMenuPositionAndRotation();
        GameEvents.OnGamePause?.Invoke(isPaused);
    }

    private void SetMenuPositionAndRotation()
    {
        if (isPaused)
        {
            Player.Instance.GetComponent<ActionBasedContinuousMoveProvider>().moveSpeed = 0f;
            Player.Instance.GetComponent<ActionBasedContinuousTurnProvider>().turnSpeed = 0f;
        }
        else
        {
            Player.Instance.GetComponent<ActionBasedContinuousMoveProvider>().moveSpeed = initialMoveSpeed;
            Player.Instance.GetComponent<ActionBasedContinuousTurnProvider>().turnSpeed = initialTurnSpeed;
        }

        if (this != null)
        {
            this.gameObject.SetActive(!this.gameObject.activeSelf);
        }
        
        if (!this.gameObject.activeSelf || Camera.main == null) return;
        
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
        SaveSetting("VignetteAperture", vignetteScaleSlider.value);
    }
    
    public void AdjustMainVolume()
    {
        
        var volume = mainVolumeSlider.value;
        float volumeInDecibels;

        if (volume > 0)
        {
            volumeInDecibels = 20.0f * Mathf.Log10(volume);
        }
        else
        {
            volumeInDecibels = -80.0f;
        }
        
        masterAudioMixer.SetFloat("masterVolume", volumeInDecibels);
        SaveSetting("MainVolume", mainVolumeSlider.value);
    }

    public void AdjustMusicVolume()
    {

        var volume = musicVolumeSlider.value;
        float volumeInDecibels;

        if (volume > 0)
        {
            volumeInDecibels = 20.0f * Mathf.Log10(volume);
        }
        else
        {
            volumeInDecibels = -80.0f;
        }
        
        masterAudioMixer.SetFloat("musicVolume", volumeInDecibels);
        SaveSetting("MusicVolume", musicVolumeSlider.value);
    }
    
    public void AdjustSfxVolume()
    {
        
        var volume = sfxVolumeSlider.value;
        float volumeInDecibels;

        if (volume > 0)
        {
            volumeInDecibels = 20.0f * Mathf.Log10(volume);
        }
        else
        {
            volumeInDecibels = -80.0f;
        }
        
        masterAudioMixer.SetFloat("sfxVolume", volumeInDecibels);
        SaveSetting("SfxVolume", sfxVolumeSlider.value);
    }
    
    public void ToggleMovementVignette()
    {
        vignette.locomotionVignetteProviders[1].enabled = !vignette.locomotionVignetteProviders[1].enabled;
        
        if (vignette.locomotionVignetteProviders[1].enabled)
        {
            vignetteScaleSlider.gameObject.SetActive(true);
            vignetteScaleLabel.SetActive(true);
        }
        else if (!vignette.locomotionVignetteProviders[1].enabled && !vignette.locomotionVignetteProviders[0].enabled)
        {
            vignetteScaleSlider.gameObject.SetActive(false);
            vignetteScaleLabel.SetActive(false);
        }
        SaveSetting("MovementVignette", vignette.locomotionVignetteProviders[1].enabled ? 1 : 0);
    }
    
    public void ToggleTurningVignette()
    {
        vignette.locomotionVignetteProviders[0].enabled = !vignette.locomotionVignetteProviders[0].enabled;
        
        if (vignette.locomotionVignetteProviders[0].enabled)
        {
            vignetteScaleSlider.gameObject.SetActive(true);
            vignetteScaleLabel.SetActive(true);
        }
        else if (!vignette.locomotionVignetteProviders[1].enabled && !vignette.locomotionVignetteProviders[0].enabled)
        {
            vignetteScaleSlider.gameObject.SetActive(false);
            vignetteScaleLabel.SetActive(false);
        }
        SaveSetting("TurningVignette", vignette.locomotionVignetteProviders[0].enabled ? 1 : 0);
    }

    public void ToggleEnemyOutlines(Toggle toggle)
    {
        toggleEnemyOutlines = toggle.isOn;
        GameEvents.OnEnemyOutlinesChanged?.Invoke(toggleEnemyOutlines);
        SaveSetting("EnemyOutlines", toggleEnemyOutlines ? 1 : 0);
    }
    
    public void ToggleAnimalOutlines(Toggle toggle)
    {
        toggleAnimalOutlines = toggle.isOn;
        GameEvents.OnAnimalOutlinesChanged?.Invoke(toggleAnimalOutlines);
        SaveSetting("AnimalOutlines", toggleAnimalOutlines ? 1 : 0);
    }
    
    public void ToggleItemOutlines(Toggle toggle)
    {
        toggleItemOutlines = toggle.isOn;
        GameEvents.OnItemOutlinesChanged?.Invoke(toggleItemOutlines);
        SaveSetting("ItemOutlines", toggleItemOutlines ? 1 : 0);
        
    }

    public void SetGrabMode()
    {
        grabModeToggle = !grabModeToggle;
        
        if (grabModeToggle)
        {
            grabModeLabel.GetComponent<TextMeshProUGUI>().text = "Grab Mode: Toggle";
            
            foreach (var controller in controllers)
            {
                var rayInteractor = controller.GetComponent<XRRayInteractor>();
                rayInteractor.selectActionTrigger = XRBaseControllerInteractor.InputTriggerType.Toggle;
            }
        }
        else
        {
            grabModeLabel.GetComponent<TextMeshProUGUI>().text = "Grab Mode: Hold";
            
            foreach (var controller in controllers)
            {
                var rayInteractor = controller.GetComponent<XRRayInteractor>();
                rayInteractor.selectActionTrigger = XRBaseControllerInteractor.InputTriggerType.State;
            }
        }
        
        SaveSetting("GrabMode", grabModeToggle ? 1 : 0);
    }

    public void SetPlayMode(int playMode)
    {
        Vector3 localScale = playerScaler.transform.localScale;

        // 0 = sitting, 1 = standing
        switch (playMode)
        {
            case 0:
                localScale.y = 1f;
                break;
            case 1:
                localScale.y = 0.9f;
                break;
        }
        
        playerScaler.transform.localScale = localScale;
        SaveSetting("PlayMode", playMode);
    }
    
    public void ReturnToMainMenu(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }
    
    private void SaveSetting<T>(string key, T value)
    {
        switch (value)
        {
            case float floatValue:
                PlayerPrefs.SetFloat(key, floatValue);
                break;
            case int intValue:
                PlayerPrefs.SetInt(key, intValue);
                break;
            case string stringValue:
                PlayerPrefs.SetString(key, stringValue);
                break;
            case bool boolValue:
                PlayerPrefs.SetInt(key, boolValue ? 1 : 0);
                break;
        }
    }
    
    private T LoadSetting<T>(string key, T defaultValue)
    {
        return defaultValue switch
        {
            float => (T)(object)PlayerPrefs.GetFloat(key, (float)(object)defaultValue),
            int => (T)(object)PlayerPrefs.GetInt(key, (int)(object)defaultValue),
            string => (T)(object)PlayerPrefs.GetString(key, (string)(object)defaultValue),
            bool => (T)(object)(PlayerPrefs.GetInt(key, (bool)(object)defaultValue ? 1 : 0) == 1),
            // If the type is not supported, return the default value
            _ => defaultValue,
        };
    }
    
    private void LoadSettings()
    {
        mainVolumeSlider.value = LoadSetting("MainVolume", 1f);
        musicVolumeSlider.value = LoadSetting("MusicVolume", 1f);
        sfxVolumeSlider.value = LoadSetting("SfxVolume", 1f);
        vignetteScaleSlider.value = LoadSetting("VignetteAperture", 1f);
        
        // setting the vignette toggle calls the function because it's bound to the toggle in the inspector
        toggleTurningVignetteToggle.isOn = LoadSetting("TurningVignette", false);
        toggleMovementVignetteToggle.isOn = LoadSetting("MovementVignette", false);

        
        toggleEnemyOutlinesToggle.isOn = LoadSetting("EnemyOutlines", true);
        toggleAnimalOutlinesToggle.isOn = LoadSetting("AnimalOutlines", true);
        toggleItemOutlinesToggle.isOn = LoadSetting("ItemOutlines", true);
        
        ToggleEnemyOutlines(toggleEnemyOutlinesToggle);
        ToggleAnimalOutlines(toggleAnimalOutlinesToggle);
        ToggleItemOutlines(toggleItemOutlinesToggle);

        /*grabModeToggle = LoadSetting("GrabMode", false);
        SetGrabMode();*/
        
        grabModeButton.isOn = LoadSetting("GrabMode", false);

        int playMode = LoadSetting("PlayMode", 0);
        SetPlayMode(playMode);
    }
}
