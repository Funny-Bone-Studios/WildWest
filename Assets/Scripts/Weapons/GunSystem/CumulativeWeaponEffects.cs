using System.Collections.Generic;

public struct CumulativeWeaponEffects
{
    public int Damage;
    public int MaxAmmo;
    public float BulletSpeed;
    public float FireRate;
    public float Range;
    public List<BaseModifierSO> WeaponModifiers;
}
