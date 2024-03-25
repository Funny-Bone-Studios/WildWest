using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    
    public BoxState currentState;
    
    [SerializeField] private List<GameObject> gunList;
    [SerializeField] private Animator boxAnimator;
    [SerializeField] private Animator podiumAnimator;
    [SerializeField] private AudioClip wallsFallingSound;
    [SerializeField] private GameObject protectionBox;
    [SerializeField] private GameObject button;
    [SerializeField] private GameObject box;
    
    private static readonly int HasGun = Animator.StringToHash("HasGun");
    private static readonly int ButtonPress = Animator.StringToHash("ButtonPress");
    
    private bool buttonPressed;
    private int handContactCount;
    
    public enum BoxState
    {
        InBox,
        OutOfBox,
    }
    
    private void Awake()
    {
        currentState = BoxState.InBox;
        GameEvents.OnDroppedWeapon?.AddListener(OnWeaponDropped);
        GameEvents.OnPickupWeapon?.AddListener(OnWeaponPickup);
        GameEvents.OnGameStart.AddListener((_) => {StartGame();});
        protectionBox.SetActive(false);
    }

    private void StartGame()
    {
        podiumAnimator.SetBool(ButtonPress, true);
        buttonPressed = true;
        boxAnimator.enabled = true;
        AudioManager.Instance.PlaySFX(wallsFallingSound, transform);
        StartCoroutine(DestroyBox());
        currentState = BoxState.OutOfBox;
    }

    private void OnWeaponPickup()
    {
        switch (currentState)
        {
            case BoxState.InBox:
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

                break;
            }
            case BoxState.OutOfBox:
                StopAllCoroutines();
                break;
        }
    }

    private void OnWeaponDropped()
    {
        var positionData = new GunPositionData();

        switch (currentState)
        {
            case BoxState.InBox:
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

                
                    positionData = new GunPositionData
                    {
                        position = Player.Instance.CurrentGun.initialPosition,
                        rotation = Player.Instance.CurrentGun.initialRotation,
                        parent = box.transform
                    };
                }
            
                SetPositionToBackpack(positionData);
                break;
            }
            case BoxState.OutOfBox:
            {
               
                Player.Instance.CurrentGun.rb.constraints = RigidbodyConstraints.None;
                StartCoroutine(WaitSetPositionToBackpack());
                break;
            }
        }
    }

    private void SetPositionToBackpack(GunPositionData positionData)
    {
        Player.Instance.CurrentGun.SetGunPosition(positionData);
    }
    
    private IEnumerator WaitSetPositionToBackpack()
    {
        yield return new WaitForSeconds(3f);
        var backpackTransform = Backpack.Instance.transform;
        var positionData = new GunPositionData
        {
            position = Backpack.Instance.boxCollider.bounds.center,
            rotation = backpackTransform.rotation,
            parent = backpackTransform
        };
        SetPositionToBackpack(positionData);
    }
    
    private IEnumerator DestroyBox()
    {
        yield return new WaitForSeconds(2f);
        Destroy(box);
    }
    
}
