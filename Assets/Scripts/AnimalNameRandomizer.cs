using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AnimalNameRandomizer : MonoBehaviour
{
   [SerializeField] private string[] nameList;
   [SerializeField] private TextMeshProUGUI nameTag;

   private void Start()
   {
      nameTag.text = nameList[UnityEngine.Random.Range(0, nameList.Length)];
   }

   private void Update()
   {
      transform.LookAt(Player.Instance.transform);
      transform.Rotate(0, 180, 0);
   }
}
