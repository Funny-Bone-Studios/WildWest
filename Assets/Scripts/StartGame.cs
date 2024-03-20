using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class StartGame : MonoBehaviour
{
    [SerializeField] private List<GameObject> gunList;
    [SerializeField] private Animator boxAnimator;
    [SerializeField] private Animator podiumAnimator;
    private static readonly int HasGun = Animator.StringToHash("HasGun");
    private static readonly int ButtonPress = Animator.StringToHash("ButtonPress");

    [SerializeField] string handType = "";
    private bool buttonPressed;
    
    public XRRayInteractor leftRayInteractor, rightRayInteractor;
    
    private void Awake()
    {
        GameEvents.OnDroppedWeapon?.AddListener(OnWeaponDropped);
        GameEvents.OnPickupWeapon?.AddListener(OnWeaponPickup);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Hand") && podiumAnimator.GetBool(HasGun))
        {
            podiumAnimator.SetBool(ButtonPress, true);
            buttonPressed = true;
            boxAnimator.enabled = true;
            GameEvents.OnGameStart?.Invoke();
            StartCoroutine(DestroyBox());
        }
    }

    private void OnWeaponPickup()
    {
        if (gunList.Contains(Player.Instance.CurrentGun.prefab))
        {
            gunList.Remove(Player.Instance.CurrentGun.prefab);
        }
        
        if (Player.Instance.CurrentGun != null)
        {
            podiumAnimator.SetBool(HasGun, true);
            DetectHand();
            ToggleInteractor();
        }
    }

    private void OnWeaponDropped()
    {
        if (!gunList.Contains(Player.Instance.CurrentGun.prefab) && !buttonPressed)
        {
            podiumAnimator.SetBool(HasGun, false);
            gunList.Add(Player.Instance.CurrentGun.prefab);
            (Player.Instance.CurrentGun.transform).SetParent(gameObject.transform.root);
            Player.Instance.CurrentGun.transform.SetPositionAndRotation(Player.Instance.CurrentGun.initialPosition, Player.Instance.CurrentGun.initialRotation);
        }
    }

    public void DetectHand()
    {
        foreach (Transform child in Player.Instance.CurrentGun.transform)
        {
            handType = child.name switch
            {
                "[Right Controller] Dynamic Attach" => "right",
                "[Left Controller] Dynamic Attach" => "left",
                _ => handType
            };
        }
    }

    private void ToggleInteractor()
    {
        switch (handType)
        {
            case "left":
                rightRayInteractor.enabled = !rightRayInteractor.enabled;
                break;
            case "right":
                leftRayInteractor.enabled = !leftRayInteractor.enabled;
                break;
        }
    }
    
    private IEnumerator DestroyBox()
    {
        yield return new WaitForSeconds(2f);
        Destroy(transform.root.gameObject);
    }
}
