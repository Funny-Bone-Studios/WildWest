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
    [SerializeField] private AudioClip wallsFallingSound;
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
            AudioManager.Instance.PlaySFX(wallsFallingSound, transform);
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
        
        Player.Instance.CurrentGun.rb.constraints = RigidbodyConstraints.None;
        
        if (Player.Instance.CurrentGun != null)
        {
            handContactCount++;
            Debug.Log(handContactCount);
            protectionBox.SetActive(true);
            podiumAnimator.SetBool(HasGun, true);
        }
    }

    private void OnWeaponDropped()
    {
        handContactCount--;
        gunList.Remove(Player.Instance.CurrentGun.prefab);
        Debug.Log(handContactCount);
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
            Player.Instance.CurrentGun.rb.velocity = Vector3.zero;
            Player.Instance.CurrentGun.rb.angularVelocity = Vector3.zero;
            Player.Instance.CurrentGun.rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }
    
    private IEnumerator DestroyBox()
    {
        yield return new WaitForSeconds(2f);
        Destroy(transform.root.gameObject);
    }
}
