using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GameManager : MonoBehaviour
{
    
    public BoxState currentState;
    
    [SerializeField] private List<GameObject> gunList;
    [SerializeField] private Animator boxAnimator;
    [SerializeField] private Animator podiumAnimator;
    [SerializeField] private AudioClip wallsFallingSound;
    [SerializeField] private GameObject button;
    [SerializeField] private GameObject box;
    [SerializeField] private GameObject boxBarriers;
    
    public static GameManager Instance { get; private set; }
    
    public bool gameLost;
    public bool gameWon;
    
    private static readonly int HasGun = Animator.StringToHash("HasGun");
    private static readonly int ButtonPress = Animator.StringToHash("ButtonPress");
    
    private List<XRGrabInteractable> grabInteractables;
    
    private bool buttonPressed;
    private int handContactCount;
    private bool gameStarted;

    public List<GameObject> WaveCleanupList { get;} = new List<GameObject>();
    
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
        GameEvents.OnNextWave?.AddListener(WaveCleanup);
        grabInteractables = new List<XRGrabInteractable>(box.GetComponentsInChildren<XRGrabInteractable>());
        
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
        
    }

    private void StartGame()
    {
        if (gameStarted) return;
        Destroy(boxBarriers);
        gameStarted = true;
        podiumAnimator.SetBool(ButtonPress, true);
        buttonPressed = true;
        boxAnimator.enabled = true;
        AudioManager.Instance.PlaySFX(wallsFallingSound, transform);
        var destroyBox = box.GetComponent<DestroyBox>();
        destroyBox.StartDestroyBox();
        currentState = BoxState.OutOfBox;
    }

    private void OnWeaponPickup(GameObject weapon)
    {
        if (!weapon.TryGetComponent(out BaseGunManager _)) return;
        
        switch (currentState)
        {
            case BoxState.InBox:
            {
                if (gunList.Contains(Player.Instance.CurrentGun.prefab))
                {
                    gunList.Remove(Player.Instance.CurrentGun.prefab);
                }
                
                foreach (var grabInteractable in grabInteractables)
                {
                    if (grabInteractable.gameObject == Player.Instance.CurrentGun.gameObject)
                    {
                        continue;
                    }

                    grabInteractable.enabled = false;
                }
        
                if (Player.Instance.CurrentGun != null)
                {
                    handContactCount++;
                    podiumAnimator.SetBool(HasGun, true);
                }

                break;
            }
            case BoxState.OutOfBox:
            {
                SetScale();
                StopAllCoroutines();
                break;
            }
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
                if (!gunList.Contains(Player.Instance.CurrentGun.prefab) && !buttonPressed)
                {
                    if (handContactCount == 0)
                    {
                        podiumAnimator.SetBool(HasGun, false);
                    }
           
                    gunList.Add(Player.Instance.CurrentGun.prefab);
                    
                    foreach (var grabInteractable in grabInteractables)
                    {
                        if (grabInteractable.gameObject == Player.Instance.CurrentGun.gameObject)
                        {
                            continue;
                        }

                        grabInteractable.enabled = true;
                    }
                
                    positionData = new GunPositionData
                    {
                        position = Player.Instance.CurrentGun.initialPosition,
                        rotation = Player.Instance.CurrentGun.initialRotation,
                        parent = box.transform
                    };
                }
            
                Player.Instance.CurrentGun.rb.constraints = RigidbodyConstraints.FreezeAll;
                SetPosition(positionData);
                break;
            }
            case BoxState.OutOfBox:
            {
                
                if (Player.Instance.CurrentGun.transform.parent != Backpack.Instance.transform)
                {
                    Player.Instance.CurrentGun.rb.constraints = RigidbodyConstraints.None;
                }
                
                StartCoroutine(WaitSetPosition());
                break;
            }
        }
    }

    private static void SetPosition(GunPositionData positionData)
    {
        Player.Instance.CurrentGun.rb.constraints = RigidbodyConstraints.FreezeAll;
        Player.Instance.CurrentGun.SetGunPosition(positionData);
        SetScale();
    }
    
    private static void SetScale()
    {
        if (Player.Instance.CurrentGun.transform.parent == Backpack.Instance.transform)
        {
            Backpack.Instance.ScaleColliderForBackpack();
        }
        else
        {
            Player.Instance.CurrentGun.bc.size = Player.Instance.CurrentGun.boxColliderSize;
            Player.Instance.CurrentGun.bc.center = Player.Instance.CurrentGun.boxColliderCenter;
        }
    }
    
    private static IEnumerator WaitSetPosition()
    {
        yield return new WaitForSeconds(3f);
        
        if (Player.Instance.CurrentGun.transform.parent != null)
        {
            yield break;
        }

        var backpackTransform = Backpack.Instance.transform;
        var positionData = new GunPositionData
        {
            position = Backpack.Instance.boxCollider.bounds.center,
            rotation = backpackTransform.rotation,
            parent = backpackTransform
        };
        SetPosition(positionData);
    }

    // cleans up the remaining robot parts after each wave
    private void WaveCleanup()
    {
        foreach (GameObject robotPart in WaveCleanupList)
        {
            Destroy(robotPart);
        }
        
        WaveCleanupList.Clear();
    }
    
    private void OnDestroy()
    {
        GameEvents.OnDroppedWeapon?.RemoveListener(OnWeaponDropped);
        GameEvents.OnPickupWeapon?.RemoveListener(OnWeaponPickup);
        GameEvents.OnNextWave?.RemoveListener(WaveCleanup);
        GameEvents.OnGameStart.RemoveListener((_) => {StartGame();});
    }
    
}
