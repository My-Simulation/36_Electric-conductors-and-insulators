using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OndropDown : MonoBehaviour
{
    public GameObject materialPanel;
    public GameObject arrow1;

    private int drop = 0;

    public void OnDropDown()
    {
        materialPanel.SetActive(true);
        // Rotate arrow to 180 degrees when opening
        arrow1.transform.rotation = Quaternion.Euler(0, 0, 0);
        // Call wire1 when dropdown opens
    }

    public void OffDropDown()
    {
        materialPanel.SetActive(false);
        // Reset arrow rotation to 0 degrees when closing
        arrow1.transform.rotation = Quaternion.Euler(0, 0, 180);
    }

    private void OnEnable()
    {
        // Reset rotation to 0 when enabled
        arrow1.transform.rotation = Quaternion.Euler(0, 0, 180);
    }

    public void ToggleMaterialPanel()
    {
        if (drop == 0)
        {
            drop = 1;
            OnDropDown();
        }
        else
        {
            drop = 0;
            OffDropDown();
        }
    }

    public void wire1()
    {
        arrow1.transform.rotation = Quaternion.Euler(0, 0, 180);
        // Logic for wire1 (currently just resetting rotation for consistency)
        Debug.Log("Wire1 called!");
        // If wire1 needs specific behavior, add it here
    }
}