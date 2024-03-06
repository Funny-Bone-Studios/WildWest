using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponModifier", menuName = "ScriptableObjects/WeaponModifier")]
public class WeaponModifierScriptableObject : ScriptableObject
{
    public string ModifierName;
    [TextArea(3, 10)]
    public string ModifierDescription;
    public Texture2D ModifierIcon;
    public BaseWeaponModifier Modifier;
    [Range(0, 1)]
    public float spawnChance;
}
