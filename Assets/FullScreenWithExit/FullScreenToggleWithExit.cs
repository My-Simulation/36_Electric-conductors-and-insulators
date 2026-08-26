using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FullScreenToggleWithExit : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void RequestFullscreen();

    private float lastTapTime = 0f;
    private float doubleTapDelay = 0.3f;

    [Header("UI data")]
    public Button fullscreenBtn;
    public Image fullScreenBtnImg;
    public Sprite fullscreenSprite;
    public Sprite minScreenSprite;

    //public TMP_Text TMP_Text;
    private bool lastFullscreenState;

    private void Start()
    {
        lastFullscreenState = Screen.fullScreen;
    }
    void Update()
    {
        // Touch-based double-tap (for mobile)

        
         //Mouse double-click (for desktop)
        if (Input.GetMouseButtonDown(0))
        {
            if (Time.time - lastTapTime < doubleTapDelay)
            {
                ToggleFullScreen();
            }

            lastTapTime = Time.time;

        }

        if (Screen.fullScreen != lastFullscreenState)
        {
            lastFullscreenState = Screen.fullScreen;
            UpdateBtnSprite(Screen.fullScreen);
        }

    }

    void ToggleFullScreen()
    {
        if (!Screen.fullScreen)
        {
            Screen.fullScreen = true;
        }
    }

    public void M_OnToggleButton()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
            RequestFullscreen();
#else
        Screen.fullScreen = !Screen.fullScreen;
#endif
    }


    public void UpdateBtnSprite(bool isFullScreen)
    {
        if (fullScreenBtnImg == null) return;

        fullScreenBtnImg.sprite = isFullScreen ? fullscreenSprite : minScreenSprite;
    }

}