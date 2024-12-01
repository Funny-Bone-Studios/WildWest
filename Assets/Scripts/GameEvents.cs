using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public static class GameEvents
{
    public static readonly UnityEvent OnPlayerDied = new UnityEvent();
    public static readonly UnityEvent OnReload = new UnityEvent();
    public static readonly UnityEvent OnNextWave = new UnityEvent();
    public static readonly UnityEvent<Collider> OnGameStart = new UnityEvent<Collider>();
    public static readonly UnityEvent OnDroppedWeapon = new UnityEvent();
    public static readonly UnityEvent<GameObject> OnPickupWeapon = new UnityEvent<GameObject>();
    public static readonly UnityEvent<bool> OnEnemyOutlinesChanged = new UnityEvent<bool>();
    public static readonly UnityEvent<bool> OnAnimalOutlinesChanged = new UnityEvent<bool>();
    public static readonly UnityEvent<bool> OnItemOutlinesChanged = new UnityEvent<bool>();
    public static readonly UnityEvent<int> OnPlayerHealthChanged = new UnityEvent<int>();
    public static readonly UnityEvent<bool> OnGamePause = new UnityEvent<bool>();
}
