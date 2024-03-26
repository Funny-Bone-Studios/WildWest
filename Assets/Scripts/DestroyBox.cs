using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyBox : MonoBehaviour
{
    
    public void StartDestroyBox()
    {
        StartCoroutine(DestroyBoxCoroutine());
    }
    
    private IEnumerator DestroyBoxCoroutine()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
