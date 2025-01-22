using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PlayerGunManager : BaseGunManager
{
    [SerializeField] protected Material gunMaterialReloading;
    private XRGrabInteractable grabInteractable;
    private readonly Dictionary<XRBaseInteractor, Coroutine> hapticCoroutines = new Dictionary<XRBaseInteractor, Coroutine>();
    private MeshRenderer meshRenderer;
    
    // VR Controller Haptics
    [Header("Haptics Settings")]
    [Range(0, 1)]
    public float intensity;
    public float duration;

    protected override void Start()
    {
        base.Start();
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.hoverEntered.AddListener(OnHoverEnter);
        grabInteractable.hoverExited.AddListener(OnHoverExit);
        meshRenderer = gameObject.GetComponent<MeshRenderer>() ? gameObject.GetComponent<MeshRenderer>() : gameObject.GetComponentInChildren<MeshRenderer>();
    }

    public override void Shoot()
    {
        if (!CanShoot || Reloading) return;
        if (GameManager.Instance.gameWon || GameManager.Instance.gameLost || Settings.Instance.isPaused) return;

        if (CurrentAmmo <= 1)
        {
            TriggerHaptic();
            FireBullets();
            StartReloading();
            return;
        }
        
        if (GameManager.Instance.currentState == GameManager.BoxState.OutOfBox)
        {
            CurrentAmmo--;
        }

        TriggerHaptic();
        FireBullets();
            
        StartCoroutine(ControlFireRate());
    }

    protected override void StartReloading()
    {
        base.StartReloading();
        PlaySoundAndChangeMaterial(reloadingSound, gunMaterialReloading);
        StartCoroutine(DestroyGun());
    }
    
    public virtual void ChangeWeapon()
    {
        AudioManager.Instance.PlaySFX(gunPickUpSound, Player.Instance.transform, 0.6f, 6.5f);
    }
    
    protected IEnumerator DestroyGun()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }
    
    public void SetGunPosition(GunPositionData data)
    {
        transform.SetParent(data.parent);
        transform.SetPositionAndRotation(data.position, data.rotation);
    }

    protected void TriggerHaptic()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        foreach (var interactor in grabInteractable.interactorsSelecting)
        {
            var controller = interactor.transform.GetComponent<XRBaseController>();
            if (controller != null)
            {
                controller.SendHapticImpulse(intensity, duration);
            }
        }
    }
    
    //TODO: David, Jesus christ you cant just have an infinite loop. Please fix this.
    private IEnumerator HapticLoop(XRBaseInteractor interactor)
    {
        while (true)
        {
            var controller = interactor.GetComponent<XRBaseController>();
            controller.SendHapticImpulse(0.6f, 0.4f);
            yield return new WaitForSeconds(0.7f);
        }
    }
    
    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        if (transform.parent != Backpack.Instance.transform) return;

        var controller = args.interactorObject.transform.GetComponent<XRBaseController>();
        if (controller != null)
        {
            var coroutine = StartCoroutine(HapticLoop(controller.transform.GetComponent<XRBaseInteractor>()));
            var interactor = args.interactorObject.transform.GetComponent<XRBaseInteractor>();
            hapticCoroutines[interactor] = coroutine;
        }
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        var interactor = args.interactorObject.transform.GetComponent<XRBaseInteractor>();;
        if (hapticCoroutines.TryGetValue(interactor, out var coroutine))
        {
            StopCoroutine(coroutine);
            hapticCoroutines.Remove(interactor);
        }
    }
    
    protected void PlaySoundAndChangeMaterial(AudioClip sound, Material material)
    {
        AudioManager.Instance.PlaySFX(sound, transform);
        var materialArray = new Material[meshRenderer.materials.Length];
        for (var i = 0; i < meshRenderer.materials.Length; i++)
        {
            materialArray[i] = material;
        }
        meshRenderer.materials = materialArray;
    }
}
