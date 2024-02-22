using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public static class GameEvents
{
    public static UnityEvent OnPlayerDied;
    public static UnityEvent<Animator[]> OnWeaponPickup;
    public static UnityEvent OnWeaponDrop;
    public static UnityEvent<BaseBulletType> OnBulletPickup = new UnityEvent<BaseBulletType>();
    public static UnityEvent OnReload = new UnityEvent();
}
