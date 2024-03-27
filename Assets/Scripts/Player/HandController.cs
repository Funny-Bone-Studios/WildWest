using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class HandController : MonoBehaviour
{ 
    private Vector3 handRotClosed;
    private Vector3 handRotOpen;
    private string handType = "";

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
                HandManager.Instance.OpenLeft();
                handType = "";
                break;
            case "right":
                HandManager.Instance.OpenRight();
                handType = "";
                break;
        }
    }

    private void CloseHands()
    {
        switch (handType)
        {
            case "left":
                HandManager.Instance.CloseLeft();
                break;
            case "right":
                HandManager.Instance.CloseRight();
                break;
        }
    }
}
