using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GrabModeButton : MonoBehaviour
{
    [SerializeField] private GameObject[] controllers;
    [SerializeField] private TextMeshProUGUI selectModeText;
    private readonly XRBaseControllerInteractor.InputTriggerType[] selectModes = { XRBaseControllerInteractor.InputTriggerType.State, XRBaseControllerInteractor.InputTriggerType.Toggle };
    private XRBaseControllerInteractor.InputTriggerType currentSelectMode;


    private void Start()
    {
        currentSelectMode = XRBaseControllerInteractor.InputTriggerType.State;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Hand")) return;

        // set the select mode to the next mode in the array
        var index = Array.IndexOf(selectModes, currentSelectMode) + 1;
        if (index >= selectModes.Length)
        {
            index = 0;
        }
        currentSelectMode = selectModes[index];

        if (currentSelectMode == XRBaseControllerInteractor.InputTriggerType.State)
        {
            selectModeText.text = "Grab Mode: Hold";
        }
        else
        {
            selectModeText.text = "Grab Mode: " + currentSelectMode;
        }

        foreach (var controller in controllers)
        {
            var rayInteractor = controller.GetComponent<XRRayInteractor>();
            rayInteractor.selectActionTrigger = currentSelectMode;
        }
    }
}
