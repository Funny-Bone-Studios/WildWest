using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateCow : MonoBehaviour
{
    [SerializeField] private Transform centerPoint;
    // Update is called once per frame
    void Update()
    {
        /// Rotate the cow around the center point
        transform.RotateAround(centerPoint.position, Vector3.up, 20 * Time.deltaTime);
    }
}
