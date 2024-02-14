using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BulletTypesList", menuName = "ScriptableObjects/BulletTypesList", order = 1)]
public class BulletTypesList : ScriptableObject
{
    public BaseBulletType[] bulletTypes;
}
