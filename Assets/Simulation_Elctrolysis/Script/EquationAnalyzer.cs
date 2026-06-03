using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
public class EquationAnalyzer : MonoBehaviour
{
    public Slot[] slots;
    public Button checkButton;
    public int requiredItemCount = 3;
    public bool IsEquationSolved { get; private set; }
    private GameObject[] draggableItems; // Reference to all draggable items

    private void OnEnable()
    {
        IsEquationSolved = false;
        // Find all draggable items (assuming they have the Item component)
        draggableItems = GameObject.FindObjectsOfType<Item>().Select(item => item.gameObject).ToArray();
        ResetState();
        Item[] items = FindObjectsOfType<Item>();

        foreach(var i in items)
        {
            i.gameObject.SetActive(true);
        }
    }

    public void CheckSequence()
    {
        if (slots == null || slots.Length < requiredItemCount) return;

        bool allSlotsFilled = true;

        for (int i = 0; i < requiredItemCount; i++)
        {
            // Check if the slot's child Text is active
            if (!slots[i].transform.GetChild(0).gameObject.activeSelf)
            {
                allSlotsFilled = false;
                break;
            }
        }

        if (allSlotsFilled)
        {
            checkButton.gameObject.SetActive(true);
            IsEquationSolved = true;
        }
        else
        {
            checkButton.gameObject.SetActive(false);
            IsEquationSolved = false;
        }
    }

    public void TurnOff()
    {
        gameObject.SetActive(false);
    }

    public bool CheckItem(int n, Slot slot)
    {
        return Array.IndexOf(slots, slot) == n;
    }

    // Reset function called by the OK button
    public void ResetState()
    {
        // Deactivate all slot children and reset slots
        foreach (Slot slot in slots)
        {
            slot.ResetSlot();
        }

        // Reactivate all draggable items and reset their positions
        foreach (GameObject item in draggableItems)
        {
            item.SetActive(true);
            if (item.TryGetComponent<DragHandler>(out var dragHandler))
            {
                dragHandler.ReturnToInitialPosition();
                dragHandler.canvasGroup.blocksRaycasts = true;
            }
            
        }

        // Reset the equation state
        IsEquationSolved = false;
        checkButton.gameObject.SetActive(false);

        
    }
}