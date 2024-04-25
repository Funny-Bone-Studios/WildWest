using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudCleanUp : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(CleanUp());
    }

    private IEnumerator CleanUp()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}
