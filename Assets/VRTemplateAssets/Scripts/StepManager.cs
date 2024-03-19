using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Unity.VRTemplate
{
    /// <summary>
    /// Controls the steps in the in coaching card.
    /// </summary>
    public class StepManager : MonoBehaviour
    {
        [Serializable]
        class Step
        {
            [SerializeField]
            public GameObject stepObject;

            [SerializeField]
            public string buttonText;
        }

        [SerializeField]
        public TextMeshProUGUI m_StepButtonTextField;

        [SerializeField]
        List<Step> m_StepList = new List<Step>();

        int m_CurrentStepIndex = 0;

        public void Next()
        {
            m_StepList[m_CurrentStepIndex].stepObject.SetActive(false);
            m_CurrentStepIndex = (m_CurrentStepIndex + 1) % m_StepList.Count;
            m_StepList[m_CurrentStepIndex].stepObject.SetActive(true);
        }
        
        public void Previous()
        {
            m_StepList[m_CurrentStepIndex].stepObject.SetActive(false);
            
            if (m_CurrentStepIndex == 0)
            {
                m_CurrentStepIndex = m_StepList.Count - 1;
                Debug.Log(m_CurrentStepIndex);
            }
            else
            {
                m_CurrentStepIndex = (m_CurrentStepIndex - 1) % m_StepList.Count;
            }
            
            m_StepList[m_CurrentStepIndex].stepObject.SetActive(true);
        }
    }
}
