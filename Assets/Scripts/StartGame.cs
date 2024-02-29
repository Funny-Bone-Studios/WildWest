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
            Player.Instance.CurrentGun.transform.SetParent(null);
        }
        
        if (Player.Instance.CurrentGun != null)
        {
            podiumAnimator.SetBool(HasGun, true);
        }
    }

    private void OnWeaponDropped()
    {
        podiumAnimator.SetBool(HasGun, false);
        if (!gunList.Contains(Player.Instance.CurrentGun.prefab))
        {
            gunList.Add(Player.Instance.CurrentGun.prefab);
            (Player.Instance.CurrentGun.transform).SetParent(gameObject.transform);
            Player.Instance.CurrentGun.transform.SetPositionAndRotation(Player.Instance.CurrentGun.initialPosition, Player.Instance.CurrentGun.initialRotation);
        }
    }

    private IEnumerator DestroyBox()
    {
        yield return new WaitForSeconds(2f);
        Destroy(transform.root.gameObject);
    }
}
