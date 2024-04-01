using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Backpack : MonoBehaviour
{
    public GameObject weapon;
    public bool canGrab;
    public BoxCollider boxCollider;
    [SerializeField] private XRInteractionManager interactionManager;
    public static Backpack Instance { get; private set; }

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
        
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
        
        GameEvents.OnReload?.AddListener(Reload);
    }

    private void OnDestroy()
    {
        GameEvents.OnReload.RemoveListener(Reload);
    }

    public void ChangeWeapon(GameObject prefab)
    {
        prefab.name = prefab.name.Replace("(Clone)", "");
        weapon = Resources.Load<GameObject>(prefab.name);
    }
    
    private void Reload()
    {
        canGrab = true;
    }
    
    private void OnTriggerStay(Collider collision)
    {
       

        if (collision.gameObject.CompareTag("Hand") && canGrab)
        {
            var weaponInstance = Instantiate(weapon, boxCollider.bounds.center, transform.rotation);
            weaponInstance.transform.parent = transform;
            weaponInstance.GetComponent<BaseGunManager>().rb.isKinematic = true;
            canGrab = false;
            
            weaponInstance.transform.position += new Vector3(0, 0.1f, 0); // Change 0.1f to the desired amount

            if (weaponInstance.GetComponent<BaseGunManager>().scaleCollider)
            {
                StartCoroutine(ScaleCollider(weaponInstance));
            }

            /*List<IXRInteractor> interactors = new List<IXRInteractor>();
            interactionManager.GetRegisteredInteractors(interactors);
            foreach (var interactor in interactors)
            {
                interactor.transform.GetComponent<XRRayInteractor>().selectActionTrigger = XRBaseControllerInteractor.InputTriggerType.Toggle;
            }
            
            
            interactionManager.TryGetInteractableForCollider(collision, out var interactable);
            
            Debug.Log(interactable.transform.name);*/

            //interactionManager.SelectEnter(collision.GetComponentInChildren<IXRSelectInteractor>(), weaponInstance.GetComponent<IXRSelectInteractable>());

        }
    }

    private IEnumerator ScaleCollider(GameObject weaponInstance)
    {
        yield return new WaitForSeconds(0.1f);
        weaponInstance.GetComponent<BoxCollider>().size *= 3;
    }
}