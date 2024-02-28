using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CumulativeWeaponEffects", menuName = "ScriptableObjects/CumulativeWeaponEffects")]
public class CumulativeWeaponEffects : ScriptableObject
{
    [field: SerializeField] public int Damage { get; set; }
    [field: SerializeField] public int BulletsAmount { get; set; }
    [field: SerializeField] public float BulletSpeed { get; set; }
    [field: SerializeField] public float FireRate { get; set; }
    [field: SerializeField] public List<BaseWeaponModifier> WeaponModifiers { get; set; } = new List<BaseWeaponModifier>();
}
