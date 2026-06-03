using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class OnModelClick : MonoBehaviour
{
    public UnityEvent onClickEvent;
    public bool isLaserLight;
    public bool Interactable = true;
    public bool isClick;
    // Detect clicks using Unity's OnMouseDown method
    private void OnMouseDown()
    {

        isClick = true;
        if(Interactable)
        {
            onClickEvent.Invoke();
        }
        if(!isLaserLight)
        {
            gameObject.SetActive(false);
        }
    }
}