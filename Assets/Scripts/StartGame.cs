using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    [SerializeField] private List<GameObject> gunList;
    [SerializeField] private Animator boxAnimator;
    [SerializeField] private Animator podiumAnimator;
    private static readonly int HasGun = Animator.StringToHash("HasGun");
    private static readonly int ButtonPress = Animator.StringToHash("ButtonPress");

    private bool buttonPressed;
    [SerializeField] string handType;
    [SerializeField] private GameObject protectionBox;
    private int handContactCount;
    
    private void Awake()
    {
        GameEvents.OnDroppedWeapon?.AddListener(OnWeaponDropped);
        GameEvents.OnPickupWeapon?.AddListener(OnWeaponPickup);
        protectionBox.SetActive(false);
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
            handContactCount++;
            Debug.Log(handContactCount);
            //DetectHand();
            protectionBox.SetActive(true);
            podiumAnimator.SetBool(HasGun, true);
        }
    }

    private void OnWeaponDropped()
    {
        handContactCount--;
        gunList.Remove(Player.Instance.CurrentGun.prefab);
        Debug.Log(handContactCount);
        //DetectHand();
        if (!gunList.Contains(Player.Instance.CurrentGun.prefab) && !buttonPressed)
        {
            if (handContactCount == 0)
            {
                protectionBox.SetActive(false);
                podiumAnimator.SetBool(HasGun, false);
            }
           
            gunList.Add(Player.Instance.CurrentGun.prefab);
            (Player.Instance.CurrentGun.transform).SetParent(gameObject.transform.root);
            Player.Instance.CurrentGun.transform.SetPositionAndRotation(Player.Instance.CurrentGun.initialPosition, Player.Instance.CurrentGun.initialRotation);
        }
    }
    
    public void DetectHand()
    {
        //if (Player.Instance.CurrentGun == null || !Player.Instance.CurrentGun.transform.hasChanged) return;
        
        foreach (Transform child in Player.Instance.CurrentGun.transform)
        {
            handType = child.name switch
            {
                "[Right Controller] Dynamic Attach" => "right",
                "[Left Controller] Dynamic Attach" => "left",
                _ => "none"
            };
        }
    }
    
    private IEnumerator DestroyBox()
    {
        yield return new WaitForSeconds(2f);
        Destroy(transform.root.gameObject);
    }
}
