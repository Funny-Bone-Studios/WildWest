using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandController : MonoBehaviour
{
    [SerializeField] private GameObject Lhand;
    [SerializeField] private GameObject Rhand;
    private Vector3 handRotClosed;
    private Vector3 handRotOpen;
    private HandManager handManager;
    private string handType = "";

    void Start()
    {
        handRotClosed = transform.localEulerAngles;
        handRotClosed.z = 90;
        transform.localRotation = Quaternion.Euler(handRotClosed);

        handRotOpen = transform.localEulerAngles;
        handRotOpen.z = 0;
        transform.localRotation = Quaternion.Euler(handRotOpen);

        handManager = Player.Instance.GetComponent<HandManager>();
    }

    public void ControlHands()
    {
        foreach (Transform child in transform)
        {
            if (child.name == "[Right Controller] Dynamic Attach")
            {
                handType = "right";
            }
            else if (child.name == "[Left Controller] Dynamic Attach")
            {
                handType = "left";
            }
        }

        CloseHands();
    }

    public void OpenHands()
    {
        if (handType == "left")
        {
            //Lhand.transform.rotation = Quaternion.Euler(handRotOpen);
            handManager.OpenLeft();
            handType = "";
        }
        else if (handType == "right")
        {
            //Rhand.transform.rotation = Quaternion.Euler(handRotOpen);
            handManager.OpenRight();
            handType = "";
        }
    }

    private void CloseHands()
    {
        if (handType == "left")
        {
            //Lhand.transform.rotation = Quaternion.Euler(handRotClosed);
            handManager.CloseLeft();
        }
        else if (handType == "right")
        {
            //Rhand.transform.rotation = Quaternion.Euler(handRotClosed);
            handManager.CloseRight();
        }
    }
}
