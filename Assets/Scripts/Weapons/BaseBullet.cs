using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBullet : MonoBehaviour
{
    [SerializeField] protected float bulletDestroyTime;

    public BaseGunManager GunManager;
    public List<BaseModifierSO> weaponModifiers {  get; set; } = new List<BaseModifierSO>();
    private List<Collider> collidedObjects = new List<Collider>();
    private bool clearCollisionListInProgress;
    
    private void Update()
    {
        transform.Translate(Vector3.forward * (GunManager.BulletSpeed * Time.deltaTime));
    }
    
    protected void Start()
    {
        StartCoroutine(DestroyBullet());
        ModifierData data = new ModifierData
        {
            BulletRef = gameObject,
            CurrentGun = GunManager,
        };

        foreach (var modifier in weaponModifiers)
        {
            modifier.OnShoot(data);
        }
    }

    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(bulletDestroyTime);
        Destroy(gameObject);
    }
    
    public void SetGun(BaseGunManager gun)
    {
        GunManager = gun;
    }
    
    protected virtual void OnTriggerEnter(Collider collision)
    {
        UpdateCollidedObjects(collision);
        HandleBulletCollision(collision);
    }
    

    protected virtual void OnCollisionEnter(Collision collision)
    {
        UpdateCollidedObjects(collision.collider);
        HandleBulletCollision(collision.collider);
    }
    
    private void HandleBulletCollision(Collider collision)
    {

        var damageable = collision.gameObject.transform.root.GetComponent<IDamageable>();
        var modifierData = new ModifierData
        {
            Damageable = damageable,
            Col = collision,
            BulletRef = gameObject,
            CurrentGun = GunManager,
        };

        foreach (var modifier in weaponModifiers)
        {
            modifier.OnImpact(modifierData);
        }
        
        damageable?.ReceiveDamage(GunManager.Damage, collision, gameObject);
        
        //Destroy(gameObject);
    }
    
    private void UpdateCollidedObjects(Collider collision)
    {
        collidedObjects.Add(collision);
        StartCoroutine(ClearCollidedObjects());
    }
    
    IEnumerator ClearCollidedObjects()
    {
        if (clearCollisionListInProgress) yield break;
        
        clearCollisionListInProgress = true;
        yield return new WaitForSeconds(0.1f);
        clearCollisionListInProgress = false;
        collidedObjects.Clear();
    }
    
}
