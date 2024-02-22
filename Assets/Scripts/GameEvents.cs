using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public static class GameEvents
{
    public static readonly UnityEvent OnPlayerDied = new UnityEvent();
    public static UnityEvent<Animator[]> OnWeaponPickup;
    public static UnityEvent OnWeaponDrop;
    public static UnityEvent OnReload = new UnityEvent();
    public static readonly UnityEvent<BaseWeaponModifier> OnBulletPickup = new UnityEvent<BaseWeaponModifier>();
    public static readonly UnityEvent<int> OnEnemyKilled = new UnityEvent<int>();
    public static readonly UnityEvent OnLevelUp = new UnityEvent();
    public static readonly UnityEvent OnNextWave = new UnityEvent();
}
