using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XPManager : MonoBehaviour
{
    private int currentXp;
    private int xpToNextLevel;
    private int currentLevel;
    private int maxLevel;
    [SerializeField] private float xpIncreaseMultiplier = 1.5f;

    private void Awake()
    {
        GameEvents.OnEnemyKilled?.AddListener(OnEnemyKilled);
    }
    
    private void OnEnemyKilled(int xp)
    {
        currentXp += xp;
        if (currentXp >= xpToNextLevel)
        {
            LevelUp();
        }
    }
    
    private void LevelUp()
    {
        GameEvents.OnLevelUp?.Invoke();
        
        currentLevel++;
        if (currentLevel >= maxLevel)
        {
            currentLevel = maxLevel;
            return;
        }
        currentXp -= xpToNextLevel;
        xpToNextLevel = (int) (xpToNextLevel * xpIncreaseMultiplier);
    }
    
    
}
