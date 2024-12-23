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
        
        //LoadSettings();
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

        if (gameObject != null)
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }
        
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
        //SaveSettings();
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
        
        //SaveSettings();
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
        
        //SaveSettings();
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
        
        //SaveSettings();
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
        
        //SaveSettings();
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
        
        //SaveSettings();
    }

    public void ToggleEnemyOutlines(Toggle toggle)
    {
        toggleEnemyOutlines = toggle.isOn;
        GameEvents.OnEnemyOutlinesChanged?.Invoke(toggleEnemyOutlines);
        //SaveSettings();
    }
    
    public void ToggleAnimalOutlines(Toggle toggle)
    {
        toggleAnimalOutlines = toggle.isOn;
        GameEvents.OnAnimalOutlinesChanged?.Invoke(toggleAnimalOutlines);
        //SaveSettings();
    }
    
    public void ToggleItemOutlines(Toggle toggle)
    {
        toggleItemOutlines = toggle.isOn;
        GameEvents.OnItemOutlinesChanged?.Invoke(toggleItemOutlines);
        //SaveSettings();
        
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
    }
    
    public void ReturnToMainMenu(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }

    /*private void SaveSettings()
    {
        PlayerPrefs.SetFloat("mainVolume", mainVolumeSlider.value);
        PlayerPrefs.SetFloat("musicVolume", musicVolumeSlider.value);
        Debug.Log(musicVolumeSlider.value);
        PlayerPrefs.SetFloat("sfxVolume", sfxVolumeSlider.value);
        PlayerPrefs.SetFloat("vignetteAperture", vignetteScaleSlider.value);
        PlayerPrefs.SetInt("toggleEnemyOutlines", toggleEnemyOutlines ? 1 : 0);
        PlayerPrefs.SetInt("toggleAnimalOutlines", toggleAnimalOutlines ? 1 : 0);
        PlayerPrefs.SetInt("toggleItemOutlines", toggleItemOutlines ? 1 : 0);
        PlayerPrefs.SetInt("grabModeToggle", grabModeToggle ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        if (PlayerPrefs.HasKey("mainVolume"))
        {
            mainVolumeSlider.value = PlayerPrefs.GetFloat("mainVolume");
            AdjustMainVolume();
        }

        if (PlayerPrefs.HasKey("musicVolume"))
        {
            musicVolumeSlider.value = PlayerPrefs.GetFloat("musicVolume");
            Debug.Log(musicVolumeSlider.value);
            AdjustMusicVolume();
        }

        if (PlayerPrefs.HasKey("sfxVolume"))
        {
            sfxVolumeSlider.value = PlayerPrefs.GetFloat("sfxVolume");
            AdjustSfxVolume();
        }

        if (PlayerPrefs.HasKey("vignetteAperture"))
        {
            vignetteScaleSlider.value = PlayerPrefs.GetFloat("vignetteAperture");
            AdjustVignetteAperture();
        }

        if (PlayerPrefs.HasKey("toggleEnemyOutlines"))
        {
            toggleEnemyOutlinesToggle.isOn = PlayerPrefs.GetInt("toggleEnemyOutlines") == 1;
            ToggleEnemyOutlines(toggleEnemyOutlinesToggle);
        }

        if (PlayerPrefs.HasKey("toggleAnimalOutlines"))
        {
            toggleAnimalOutlinesToggle.isOn = PlayerPrefs.GetInt("toggleAnimalOutlines") == 1;
            ToggleAnimalOutlines(toggleAnimalOutlinesToggle);
        }

        if (PlayerPrefs.HasKey("toggleItemOutlines"))
        {
            toggleItemOutlinesToggle.isOn = PlayerPrefs.GetInt("toggleItemOutlines") == 1;
            ToggleItemOutlines(toggleItemOutlinesToggle);
        }
        
        if (PlayerPrefs.HasKey("grabModeToggle"))
        {
            grabModeToggle = PlayerPrefs.GetInt("grabModeToggle") == 1;
            SetGrabMode();
        }
    }*/
}
