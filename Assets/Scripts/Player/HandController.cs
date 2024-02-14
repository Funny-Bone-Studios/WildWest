using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class HandController : MonoBehaviour
{ 
    [SerializeField] private GameObject Lhand; 
    [SerializeField] private GameObject Rhand;
    [SerializeField] private bool canRotate;
    private Vector3 handRotClosed;
    private Vector3 handRotOpen;
    private HandManager handManager;
    private string handType = "";

    private void Start()
    {
        handManager = Player.Instance.GetComponent<HandManager>();
    }

    public void ControlHands()
    {
        foreach (Transform child in transform)
        {
            handType = child.name switch
            {
                "[Right Controller] Dynamic Attach" => "right",
                "[Left Controller] Dynamic Attach" => "left",
                _ => handType
            };
        }

        CloseHands();
    }
    
    
    public void OpenHands()
    {
        switch (handType)
        {
            case "left":

                if (canRotate)
                {
                    handRotOpen = Lhand.transform.localEulerAngles;
                    handRotOpen.z = 0;
                    Lhand.transform.localRotation = Quaternion.Euler(handRotOpen);
                }

                
                handManager.OpenLeft();
                handType = "";
                break;
            case "right":

                if (canRotate)
                {
                    handRotOpen = Rhand.transform.localEulerAngles;
                    handRotOpen.z = 0;
                    Rhand.transform.localRotation = Quaternion.Euler(handRotOpen);   
                }
                
                handManager.OpenRight();
                handType = "";
                break;
        }
    }

    private void CloseHands()
    {
        switch (handType)
        {
            case "left":
                
                if (canRotate)
                {
                    handRotClosed = Lhand.transform.localEulerAngles;
                    handRotClosed.z = 90;
                    Lhand.transform.localRotation = Quaternion.Euler(handRotClosed);
                }
                
                handManager.CloseLeft();
                break;
            case "right":
                
                if (canRotate)
                {
                    handRotClosed = Rhand.transform.localEulerAngles;
                    handRotClosed.z = 90;
                    Rhand.transform.localRotation = Quaternion.Euler(handRotClosed);
                }

                handManager.CloseRight();
                break;
        }
    }
}
