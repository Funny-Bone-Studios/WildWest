using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineRunner : MonoBehaviour
{
    private static CoroutineRunner _instance;

    public static CoroutineRunner Instance
    {
        get
        {
            if (_instance) return _instance;
            GameObject go = new GameObject("CoroutineRunner");
            _instance = go.AddComponent<CoroutineRunner>();
            DontDestroyOnLoad(go);
            return _instance;
        }
    }
}
