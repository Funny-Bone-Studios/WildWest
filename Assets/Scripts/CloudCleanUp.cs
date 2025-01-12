using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudCleanUp : MonoBehaviour
{
    public bool doAutoDestroy = true;
    
    // Start is called before the first frame update
    private void Start()
    {
        if (!doAutoDestroy) return;
        
        StartCoroutine(CleanUp());
    }

    private IEnumerator CleanUp()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}
