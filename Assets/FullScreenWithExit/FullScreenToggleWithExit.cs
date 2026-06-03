using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class FullScreenToggleWithExit : MonoBehaviour
{
     [DllImport("__Internal")]
    private static extern void RequestFullscreen();

    private float lastTapTime = 0f;
    private float doubleTapDelay = 0.3f;

    [Header("UI data")]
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

        Debug.Log("toggleScreent: " + Screen.fullScreen);
        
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
        if (!Screen.fullScreen)
        {
            Screen.fullScreen = true;
            RequestFullscreen();
        }
        else
        {
            Screen.fullScreen=false;
        }
    }


    public void UpdateBtnSprite(bool isFullScreen)
    {
        if (isFullScreen)
        {
            fullScreenBtnImg.sprite = fullscreenSprite;
        }
        else
        {
            fullScreenBtnImg.sprite=minScreenSprite; 
        }
    }

}
