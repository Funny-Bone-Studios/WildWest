using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugAnims : MonoBehaviour
{
    //public Animation animationclip;
    Animator botanimator;

    public bool walktrigger;
    public bool idletrigger;
    public bool primetrigger;

    // Start is called before the first frame update
    void Start()
    {
        botanimator = GetComponent<Animator>();
        walktrigger = false;
        idletrigger = false;
        primetrigger = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("o"))
        {
            botanimator.ResetTrigger("Idle");
            botanimator.ResetTrigger("PrimeAttack");
            botanimator.SetTrigger("Walk");
        }

        if (Input.GetKeyDown("p"))
        {
            botanimator.ResetTrigger("Walk");
            botanimator.ResetTrigger("PrimeAttack");
            botanimator.SetTrigger("Idle");
        }

        if (Input.GetKeyDown("i"))
        {
            botanimator.ResetTrigger("Walk");
            botanimator.ResetTrigger("Idle");
            botanimator.SetTrigger("PrimeAttack");
        }

        if (Input.GetKeyDown("u"))
        {
            botanimator.SetTrigger("Idle2");
        }

        if (Input.GetKeyDown("y"))
        {
            botanimator.SetTrigger("Idle3");
        }
    }
}
