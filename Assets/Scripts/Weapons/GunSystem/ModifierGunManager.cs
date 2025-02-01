using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class ModifierGunManager : PlayerGunManager
{
    public static CumulativeWeaponEffects _cumulativeWeaponEffects;
    public static Type _lastGunType;
    protected List<BaseModifierSO> WeaponModifiers = new List<BaseModifierSO>();
    private bool firstGrab = true;
    
    private void SetWeaponStats()
    {

        Damage = _cumulativeWeaponEffects.Damage;
        MaxAmmo = _cumulativeWeaponEffects.MaxAmmo;
        BulletSpeed = _cumulativeWeaponEffects.BulletSpeed;
        FireRate = _cumulativeWeaponEffects.FireRate;
        Range = _cumulativeWeaponEffects.Range;
        WeaponModifiers = _cumulativeWeaponEffects.WeaponModifiers;
    }

    private void UpdateWeaponEffects()
    {
        _cumulativeWeaponEffects.Damage = Damage;
        _cumulativeWeaponEffects.MaxAmmo = MaxAmmo;
        _cumulativeWeaponEffects.BulletSpeed = BulletSpeed;
        _cumulativeWeaponEffects.FireRate = FireRate;
        _cumulativeWeaponEffects.Range = Range;
        _cumulativeWeaponEffects.WeaponModifiers = WeaponModifiers;
    }
    
    public static void ResetWeaponEffects()
    {
        _cumulativeWeaponEffects = new CumulativeWeaponEffects();
    }
    
    public void AddModifier(BaseModifierSO newModifier)
    {
        if (newModifier.isAbility)
        {
            // Check if a modifier of the same type already exists
            var existingModifier = WeaponModifiers.FirstOrDefault(m => m.GetType() == newModifier.GetType());

            if (existingModifier != null)
            {
                // Compare the values and only replace the existing modifier if the new one has a higher value
                float existingValue = Convert.ToSingle(existingModifier.CurrentValue);
                float newValue = Convert.ToSingle(newModifier.CurrentValue);

                if (newValue > existingValue)
                {
                    // Remove the existing modifier
                    WeaponModifiers.Remove(existingModifier);
                }
                else
                {
                    // If the new modifier is not greater, return without adding it
                    return;
                }
            }
        }

        // If the modifier does not exist or is not an ability, add it
        newModifier.OnSelect(this);
        WeaponModifiers.Add(newModifier);

        UpdateWeaponEffects();
        SetWeaponStats();
    }

    public override void ChangeWeapon()
    {
        base.ChangeWeapon();
        
        if (GameManager.Instance.currentState == GameManager.BoxState.InBox)
        {
            Player.Instance.CurrentGun = this;
        }
        if (_lastGunType != Player.Instance.CurrentGun.GetType())
        {
            UpdateWeaponEffects();
            _lastGunType = Player.Instance.CurrentGun.GetType();
            return;
        }
        
        

        SetWeaponStats();

        if (firstGrab)
        {
            CurrentAmmo = MaxAmmo;
            firstGrab = false;
        }
        

        _lastGunType = Player.Instance.CurrentGun.GetType();
    }

    protected override void FireBullets()
    {
        base.FireBullets();
        bulletRef.weaponModifiers = WeaponModifiers;
    }
}
