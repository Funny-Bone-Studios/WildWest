using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaveModifierTest : WaveModifierBase
{

   [SerializeField] private float spawnChanceValue;
   [SerializeField] private EnemyType.Tag targetedEnemy;
   
   public override void Effect(Wave wave)
   {
      foreach (var enemy in wave.enemyTypes.Where(enemy => enemy.tag == targetedEnemy))
      {
         enemy.spawnChance = spawnChanceValue;
      }
   }
}
