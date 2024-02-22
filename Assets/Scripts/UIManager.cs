using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject UIPanel;
    private float timeToHide = 3f;
    
    private void Awake()
    {
        GameEvents.OnBulletPickup?.AddListener(OnBulletPickup);
    }

    private void Start()
    {
        UIPanel.SetActive(false);
    }

    private void OnBulletPickup(BaseWeaponModifier weaponModifier)
    { 
        var text = weaponModifier.GetComponent<BaseWeaponModifier>().Name;
        UIPanel.GetComponentInChildren<TextMeshProUGUI>().text = text;
        StartCoroutine(ShowUI());
    }

    private IEnumerator ShowUI()
    {
        UIPanel.SetActive(true);
        yield return new WaitForSeconds(timeToHide);
        UIPanel.SetActive(false);
    }
}
