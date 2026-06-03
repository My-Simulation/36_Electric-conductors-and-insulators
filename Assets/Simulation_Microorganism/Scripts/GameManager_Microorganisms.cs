using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager_Microorganisms : MonoBehaviour
{
    public static GameManager_Microorganisms instance;
    private void Awake()
    {
        instance = this;
    }
    public GameObject Microorganisms_LabelsGameobject;
    public GameObject Microorganisms_Gameobject;
    public GameObject LabelInfoPrefab;

    public void SetLabelInfoText(string _mesg, string _mesg1)
    {
        Transform t = GameObject.Find("Canvas").transform;
        ClearAllPreviousLabelInfos();
        if (!string.IsNullOrEmpty(_mesg))
        {
            //Instantiate(LabelInfoPrefab, t, false).GetComponent<LabelBoxHandler>().Initialise(_mesg, _mesg1);
            //GameObject label = Instantiate(LabelInfoPrefab, t, false);
            //label.GetComponent<LabelBoxHandler>().Initialise(_mesg, _mesg1);
            //label.transform.SetAsFirstSibling(); // Set a
            LabelInfoPrefab.SetActive(true);
            LabelInfoPrefab.GetComponent<LabelBoxHandler>().Initialise(_mesg,_mesg1);

        }
    }
    public void ClearAllPreviousLabelInfos()
    {
        LabelBoxHandler[] allLabels = FindObjectsByType<LabelBoxHandler>(FindObjectsSortMode.None);
        LabelInfoPrefab.SetActive(false);
        if (allLabels.Length > 0)
        {
            for (int i = 0; i < allLabels.Length; i++)
            {
              //  Destroy(allLabels[i].gameObject);
            }
        }
    }
}