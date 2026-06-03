using UnityEngine;
using UnityEngine.EventSystems;

public class Slot : MonoBehaviour, IDropHandler
{
    public int slotIndex;
    private Item currentItem;
    private EquationAnalyzer equationAnalyzer;
    private GameObject slotChildText; // Reference to the child Text GameObject

    private void Start()
    {
        equationAnalyzer = GetComponentInParent<EquationAnalyzer>();
        // Assume the first child is the Text GameObject
        slotChildText = transform.GetChild(0).gameObject;
        // Ensure the child is initially inactive
        slotChildText.SetActive(false);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            RectTransform slotRect = GetComponent<RectTransform>();
            RectTransform draggedRect = eventData.pointerDrag.GetComponent<RectTransform>();

            currentItem = eventData.pointerDrag.GetComponent<Item>();
            if (currentItem == null) return;

            if (equationAnalyzer.CheckItem(currentItem.GetSequenceValue(), this))
            {
                // Correct slot: Deactivate the dragged item
                eventData.pointerDrag.SetActive(false);

                // Return the dragged item to its initial position
                if (currentItem.TryGetComponent<DragHandler>(out var dragHandler))
                {
                    dragHandler.ReturnToInitialPosition();
                }

                // Activate the slot's child Text
                slotChildText.SetActive(true);

                // Update the equation state
                equationAnalyzer.CheckSequence();
            }
            else
            {
                // Incorrect slot: Reset to initial position
                ResetItem();
                equationAnalyzer.CheckSequence();
            }
        }
    }

    public void ResetItem()
    {
        if (currentItem != null)
        {
            if (currentItem.TryGetComponent<DragHandler>(out var dragHandler))
            {
                dragHandler.ReturnToInitialPosition();
                currentItem = null;
            }
        }
    }

    public Item GetCurrentItem()
    {
        return currentItem != null ? currentItem.GetComponent<Item>() : null;
    }

    public void ResetSlot()
    {
        if (slotChildText != null)
        {
            slotChildText.SetActive(false);
        }
        currentItem = null;
    }
}