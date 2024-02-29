using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    private void Awake()
    {
        GameEvents.OnDroppedWeapon?.AddListener(CloseLid);
        GameEvents.OnPickupWeapon?.AddListener(OpenLid);
    }


    [SerializeField] private List<GameObject> gunList;
    [SerializeField] private Animator boxAnimator;
    [SerializeField] private Animator podiumAnimator;
    private static readonly int HasGun = Animator.StringToHash("HasGun");
    private static readonly int ButtonPress = Animator.StringToHash("ButtonPress");

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Hand") && podiumAnimator.GetBool(HasGun))
        {
            podiumAnimator.SetBool(ButtonPress, true);
            boxAnimator.enabled = true;
            GameEvents.OnGameStart?.Invoke();
        }
    }

    private void OpenLid()
    {
        if (Player.Instance.CurrentGun != null)
        {
            podiumAnimator.SetBool(HasGun, true);
        }
    }

    private void CloseLid()
    {
        podiumAnimator.SetBool(HasGun, false);
    }
}
