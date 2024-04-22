using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class HandController : MonoBehaviour
{ 
    private Vector3 handRotClosed;
    private Vector3 handRotOpen;
    private string handType = "";

    public void ControlHands(bool closeHands)
    {
        foreach (Transform child in transform)
        {
            handType = child.name switch
            {
                "[Right Controller] Dynamic Attach" => "right",
                "[Left Controller] Dynamic Attach" => "left",
                _ => handType
            };

            switch (handType)
            {
                case "left":
                    HandManager.Instance.SetHandState(!closeHands, true);
                    break;
                case "right":
                    HandManager.Instance.SetHandState(!closeHands, false);
                    break;
            }

            handType = ""; // Reset handType for the next iteration
        }
    }
}
