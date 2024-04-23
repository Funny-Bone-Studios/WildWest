using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class Settings : MonoBehaviour
{
    public static Settings Instance { get; private set; }
    public bool enemyOutlines = true;

    [SerializeField] private InputActionReference MenuButton;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider vignetteScaleSlider;
    [SerializeField] private TunnelingVignetteController vignette;
    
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
        volumeSlider.value = AudioListener.volume;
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
    
    public void AdjustVignetteAperture()
    {
        vignette.defaultParameters.apertureSize = vignetteScaleSlider.value;
    }

    public void AdjustVolume()
    {
        AudioListener.volume = volumeSlider.value;
    }
    
    public void ToggleMovementVignette()
    {
        vignette.locomotionVignetteProviders[1].enabled = !vignette.locomotionVignetteProviders[1].enabled;
    }
    
    public void ToggleTurningVignette()
    {
        vignette.locomotionVignetteProviders[0].enabled = !vignette.locomotionVignetteProviders[0].enabled;
    }

    public void ToggleEnemyOutlines()
    {
        enemyOutlines = !enemyOutlines;
        GameEvents.OnEnemyOutlinesChanged?.Invoke(enemyOutlines);
    }
}
