using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetInfo : MonoBehaviour
{
    [SerializeField] private string _infoText;
    [SerializeField] private string _infoText1;

    public void SetInfoOnScreen()
    {
        if (GameManager_Microorganisms.instance != null)
        {
            GameManager_Microorganisms.instance.SetLabelInfoText(_infoText, _infoText1);
        }
        else
        {
            GameManager.instance.SetLabelInfoText(_infoText, _infoText1);
        }
    }
}