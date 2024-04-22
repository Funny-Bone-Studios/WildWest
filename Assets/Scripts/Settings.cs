using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class Settings : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider vignetteScaleSlider;
    [SerializeField] private TunnelingVignetteController vignette;

    private void Start()
    {
        volumeSlider.value = AudioListener.volume;
        vignetteScaleSlider.value = vignette.defaultParameters.apertureSize;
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
}
