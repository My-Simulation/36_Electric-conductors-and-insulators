using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static QuizManager;
using TMPro;
using UnityEngine.Events;

public class Menu_POS : MonoBehaviour, IMenu
{
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] Sprite[] MenuSprites;

    [SerializeField] Button _menuButton;
    [SerializeField] Button _introductionButton;
    [SerializeField] Button _labelButton;
    [SerializeField] Button _activityButton;
    [SerializeField] Button _quizButton;
    [SerializeField] Button _observation;
    public Button MenuButton { get => _menuButton; set => _menuButton = value; }
    public Button IntroductionButton { get => _introductionButton; set => _introductionButton = value; }
    public Button LabelButton { get => _labelButton; set => _labelButton = value; }
    public Button ActivityButton { get => _activityButton; set => _activityButton = value; }
    public Button QuizButton { get => _quizButton; set => _quizButton = value; }
    public Button ObservationButton { get => _observation; set => _observation = value; }

    public List<Button> AllButtons = new List<Button>();

    void Start()
    {
        OnClick_AudioButton();
        MenuButton.onClick.AddListener(OnClick_MenuButton);
        IntroductionButton.onClick.AddListener(OnClick_IntroductionButton);
        ActivityButton.onClick.AddListener(OnClick_ActivityButton);
        QuizButton.onClick.AddListener(OnClick_QuizButton);
        LabelButton.onClick.AddListener(OnClick_LabelButton);
        _audioButton.onClick.AddListener(OnClick_AudioButton);
        if (SceneManager.GetActiveScene().name == "Simulation_Insulator")
        {
            _observation.onClick.AddListener(OnClick_Observation);
        }
        AllButtons.Add(IntroductionButton);
        AllButtons.Add(ActivityButton);
        AllButtons.Add(QuizButton);
        AllButtons.Add(LabelButton);
        if (SceneManager.GetActiveScene().name == "Simulation_Insulator")
        {
            AllButtons.Add(ObservationButton);
        }

        //Find and assign your activity from here

        if (SceneManager.GetActiveScene().name == "Simulation_Tyndall")
        {
            Activity = FindObjectOfType<Activity_Tyndall>();
        }
        else if (SceneManager.GetActiveScene().name == "Simulation_Insulator")
        {
            Activity = FindObjectOfType<Activity_Conductor>();
        }

    }
    public GameObject[] Labels;
    #region ResetRegion
    public void ResetOthers(Button btn)
    {
        QuizPanel.SetActive(false);
     //   ResetAllButtonsVisual();
        if (SceneManager.GetActiveScene().name == "Simulation_Insulator")
        {
            ObservationPanel.SetActive(false);
        }

        TipsManager.instance.ResetAllLabels();
        if (GameManager_Microorganisms.instance != null)
        {
            GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
        }
        else
        {
            GameManager.instance.ClearAllPreviousLabelInfos();
        }
        foreach (var b in AllButtons)
        {
            if (b != btn)
            {
                    if (b.GetComponent<Image>().sprite == ButtonSprites[1])
                {
                    //we need to reset this part and then move forward
                    if (b == IntroductionButton)
                    {
                        IntroductionPanel.SetActive(false);
                        Debug.Log("ibhydbchydb chvbbgffchbfgbhfg intro ");
                    }
                    else if (b == ActivityButton)
                    {
                        Activity.ResetActivity();
                        Debug.Log("ibhydbchydb chvb prC");
                    }
                    else if (b == QuizButton)
                    {
                        QuizPanel.SetActive(false);
                        Debug.Log("ibhydbchydb chvbbgffchbfgbhfg quiz");
                    }
                    else if(b == LabelButton)
                    {
                        //LabelsHolder.SetActive(false);
                        foreach (var label in Labels)
                        {
                            label.GetComponent<CanvasGroup>().alpha = 0;
                            label.GetComponent<CanvasGroup>().interactable = false;
                            label.GetComponent<CanvasGroup>().blocksRaycasts = false;
                            label.GetComponent<LineRenderer>().enabled = false;
                          //  label.transform.GetChild(1).gameObject.SetActive(false);
                        }

                        foreach (var s in TipsManager.instance.sphere)
                        {
                            s.gameObject.SetActive(false);
                        }
                        //  CameraController_LOR.instance.ResetFocus();
                        Ykt_CameraMovement.Instance.ResetToDefault();
                        Debug.Log("ibhydbchydb chvbbgffchbfgbhfg label ");
                    }

                    else if (b == ObservationButton && SceneManager.GetActiveScene().name == "Simulation_Insulator")
                    {
                        ObservationPanel.SetActive(false);
                      //  CameraController_LOR.instance.ResetFocus();
                        Ykt_CameraMovement.Instance.ResetToDefault();
                        Debug.Log("ibhydbchydb chvbbgffchbfgbhfg obser ");
                    }
                    b.GetComponent<Image>().sprite = ButtonSprites[0];
                    b.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Normal;
                   // CameraController_LOR.instance.ResetFocus();
                    Ykt_CameraMovement.Instance.ResetToDefault();
                    headPanel.SetActive(false);
                }
            }
        }
    }
    public string targetGameObjectName; // Name of the GameObject to check
    public GameObject objectToToggle;   // GameObject to enable/disable based on target activity

    void Update()
    {
        // Find the GameObject by name
        GameObject targetObject = GameObject.Find(targetGameObjectName);

        // Check if the GameObject exists
        if (targetObject != null && objectToToggle != null)
        {
            // Set objectToToggle active state based on targetObject's active state
            objectToToggle.SetActive(targetObject.activeInHierarchy);
        }
        else if (objectToToggle != null)
        {
            // If targetObject doesn't exist, disable objectToToggle
            objectToToggle.SetActive(false);
        }
    }
    #endregion
    public void OnContinueButton()
    {
        IntroductionButton.transform.GetChild(0).GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Normal;
        
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        ResetAllButtonsVisual();
        OnClick_HeadPanel("Click on the bottom left corner of your screen for more");
        AudioManager.instance.Play(15);
    }
    #region Button Clicks
    public IActivity Activity;
    public void OnClick_ActivityButton()
    {
       // CameraController_LOR.instance.ResetFocus();
        Ykt_CameraMovement.Instance.ResetToDefault();
        OnClick_MenuButton();
        ResetOthers(ActivityButton);
        UpdateButtonFonts(_activityButton);
        if (ActivityButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            ActivityButton.GetComponent<Image>().sprite = ButtonSprites[1];
            //Do the actual thing here
            Activity.StartActivity();
            AudioManager.instance.Play(2);
          //  ActivityButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
           // ActivityButton.GetComponent<Image>().sprite = ButtonSprites[0];
            Activity.ResetActivity();
            Activity.StartActivity();
            AudioManager.instance.Play(2);
          //  ActivityButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }

    }

    public GameObject IntroductionPanel;
    public void OnClick_IntroductionButton()
    {
       // CameraController_LOR.instance.ResetFocus();
        Ykt_CameraMovement.Instance.ResetToDefault();
        OnClick_MenuButton();
        ResetOthers(IntroductionButton);
        if (IntroductionButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[1];
            //Do the actual thing here
            IntroductionPanel.SetActive(true);
            AudioManager.instance.Play(1);
           // IntroductionButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
           // IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
            IntroductionPanel.SetActive(false);
            IntroductionPanel.SetActive(true);
            AudioManager.instance.Play(1);
          //  IntroductionButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        UpdateButtonFonts(_introductionButton);
        ResetAllButtonsVisual();
    }
    public GameObject LabelsHolder;
    public void OnClick_LabelButton()
    {
       // CameraController_LOR.instance.ResetFocus();
        Ykt_CameraMovement.Instance.ResetToDefault();
        ResetOthers(LabelButton);
        OnClick_MenuButton();
        UpdateButtonFonts(_labelButton);
        if (LabelButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            LabelButton.GetComponent<Image>().sprite = ButtonSprites[1];

            //Do the actual thing here
            // LabelsHolder.SetActive(true);
            foreach (var label in Labels)
            {
                label.GetComponent<CanvasGroup>().alpha = 1;
                label.GetComponent<CanvasGroup>().interactable = true;
                label.GetComponent<CanvasGroup>().blocksRaycasts = true;
                label.GetComponent<LineRenderer>().enabled = true;
               // label.transform.GetChild(1).gameObject.SetActive(true);
            }
            foreach (var s in TipsManager.instance.sphere)
            {
                s.gameObject.SetActive(true);
            }
            AudioManager.instance.Play(6);
         //   LabelButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
            //LabelButton.GetComponent<Image>().sprite = ButtonSprites[0];
           // LabelsHolder.SetActive(false);
           // LabelsHolder.SetActive(true);
          //  CameraController_LOR.instance.ResetFocus();
            Ykt_CameraMovement.Instance.ResetToDefault();
            // LabelsHolder.SetActive(true);
            foreach (var label in Labels)
            {
                label.GetComponent<CanvasGroup>().alpha = 1;
                label.GetComponent<CanvasGroup>().interactable = true;
                label.GetComponent<CanvasGroup>().blocksRaycasts = true;
                label.GetComponent<LineRenderer>().enabled = true;
               // label.transform.GetChild(1).gameObject.SetActive(true);
            }
            foreach (var s in TipsManager.instance.sphere)
            {
                s.gameObject.SetActive(true);
            }
            AudioManager.instance.Play(6);
            //   LabelButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
            OnClick_HeadPanel("Click on any label to zoom in and read about the particular component.");
        }
    }

    [SerializeField] GameObject EssentialsPanel;
    public void OnClick_MenuButton()
    {
        if (MenuButton.GetComponent<Image>().sprite == MenuSprites[0])
        {
            MenuButton.GetComponent<Image>().sprite = MenuSprites[1];

            //Do the actual thing here
            EssentialsPanel.SetActive(true);
        }
        else
        {
            MenuButton.GetComponent<Image>().sprite = MenuSprites[0];
            EssentialsPanel.SetActive(false);
        }
    }
    public GameObject headPanel;
    public void OnClick_HeadPanel(string txt)
    {
        headPanel.SetActive(true);
        headPanel.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().text = txt;
    }
    public List<Question> QuizQuestions;
    public GameObject QuizPanel;
    public void OnClick_QuizButton()
    {
      //  CameraController_LOR.instance.ResetFocus();
        Ykt_CameraMovement.Instance.ResetToDefault();
        OnClick_MenuButton();
        ResetOthers(QuizButton);
        UpdateButtonFonts(_quizButton);
        if (QuizButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            QuizButton.GetComponent<Image>().sprite = ButtonSprites[1];

            //Do the actual thing here
            QuizPanel.SetActive(true);
            QuizPanel.GetComponent<QuizManager>().Initialize(QuizQuestions, null);
            AudioManager.instance.Play(3);
       //     QuizButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
            QuizPanel.SetActive(false);
          //  QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
            QuizPanel.SetActive(true);
            QuizPanel.GetComponent<QuizManager>().Initialize(QuizQuestions, null);
            AudioManager.instance.Play(3);
       //     QuizButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
    }


    public GameObject ObservationPanel;
    public void OnClick_Observation()
    {
        OnClick_MenuButton();
        ResetOthers(ObservationButton);
        UpdateButtonFonts(_observation);
        if (ObservationButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            ObservationButton.GetComponent<Image>().sprite = ButtonSprites[1];

            //Do the actual thing here
            ObservationPanel.SetActive(true);
            AudioManager.instance.Play(9);
        //    ObservationButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
            ObservationPanel.SetActive(true);
            //  QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
            // QuizPanel.SetActive(true);
            AudioManager.instance.Play(9);
         //   ObservationButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
    }
    public Vector3 scaleInitial;
    public GameObject[] targetImageItem;
    private ActivityFocus activityFocus;
    public void ResetActivity()
    {
        foreach (GameObject target in targetImageItem)
        {
            if (target.transform.childCount > 1)
            {
                // Get the second child (index 1) and destroy it
                Transform secondChild = target.transform.GetChild(1);
                Destroy(secondChild.gameObject);
            }
            target.transform.localScale = scaleInitial;
        }
        if (FindObjectOfType<ActivityFocus>() != null)
            FindObjectOfType<ActivityFocus>().ResetActivityFocus();

        if (FindObjectOfType<CameraFocusManager>() != null)
        {
            if (FindObjectOfType<CameraFocusManager>().focusCoroutine != null)
                StopCoroutine(FindObjectOfType<CameraFocusManager>().focusCoroutine);
        }
    }
        public void ResetAllMenuButtons()
    {
        //Not implemented
    }
    #endregion

    #region Camera Focuses
    public void CameraFocusForActivity()
    {

    }

    public void CameraFocusForIntroduction()
    {

    }

    public void CameraFocusForLabel()
    {

    }

    public void CameraFocusForMenu()
    {

    }

    public void CameraFocusForQuiz()
    {

    }
    #endregion

    #region Audio
    public void WelcomeAudio()
    {
        StartCoroutine(PlayWelcomeAudio());
    }

    public void WelcomeAudio1()
    {
        StartCoroutine(PlayHookAudio());
    }

    public List<Question> HookQuestion_1;
    public List<Question> HookQuestion_2;

    IEnumerator PlayWelcomeAudio()
    {
        //Let do the hook activity here.
        yield return new WaitForSeconds(1);
       // QuizPanel.SetActive(true);
       // QuizPanel.GetComponent<QuizManager>().Initialize(HookQuestion_1, HookQuiz_1_Completed);
        yield return new WaitForSeconds(1);
        AudioManager.instance.Play(0);
    }
    IEnumerator PlayHookAudio()
    {
        //Let do the hook activity here.
        yield return new WaitForSeconds(2);
       // QuizPanel.SetActive(true);
       // QuizPanel.GetComponent<QuizManager>().Initialize(HookQuestion_1, HookQuiz_1_Completed);
       // yield return new WaitForSeconds();
        AudioManager.instance.Play(7);
    }
    void HookQuiz_1_Completed()
    {
        AudioManager.instance.Play(1);
        float length = AudioManager.instance.sounds[1].clip.length;
        StartCoroutine(WaitAndRun(() => AudioManager.instance.Play(2), length));
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(HookQuestion_2, HookQuiz_2_Completed);
    }
    void HookQuiz_2_Completed()
    {
        AudioManager.instance.Play(3);
        float length = AudioManager.instance.sounds[3].clip.length;
        StartCoroutine(WaitAndRun(() => AudioManager.instance.Play(4), length));
        QuizPanel.SetActive(false);
    }
    IEnumerator WaitAndRun(System.Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action();
    }
    #endregion

    #region AudioButton Handling
    public Sprite[] AudioSprites;
    public Button _audioButton;
    public Slider _audioSlider;
    bool isMute;
    public void OnClick_AudioButton()
    {
        if (isMute)
        {
            _audioButton.GetComponent<Image>().sprite = AudioSprites[0];
            AudioManager.instance.Unmute();
            _audioSlider.interactable = true;
            isMute = false;
            AudioManager.instance.Play(AudioManager.instance.audioIndex);
            
          //  _audioButton.GetComponent<Hover>().enabled = true;
        }
        else
        {
            _audioButton.GetComponent<Image>().sprite = AudioSprites[1];
            _audioSlider.interactable = false;
            AudioManager.instance.Mute();
            isMute = true;
            _audioButton.GetComponent<Hover>().enabled = false;
        }
    }
    #endregion


    [Header("English Fonts")]
    public TMP_FontAsset EnglishRegular;
    public TMP_FontAsset EnglishBold;

    [Header("Hindi/Marathi Fonts")]
    public TMP_FontAsset DevanagariRegular;
    public TMP_FontAsset DevanagariBold;

    [Header("Gujarati Fonts")]
    public TMP_FontAsset GujaratiRegular;
    public TMP_FontAsset GujaratiBold;

    [Header("Telugu Fonts")]
    public TMP_FontAsset TeluguRegular;
    public TMP_FontAsset TeluguBold;

    [Header("Odia Fonts")]

    public TMP_FontAsset OdiaRegular;
    public TMP_FontAsset OdiaBold;

    void GetFontsByLanguage(out TMP_FontAsset normalFont, out TMP_FontAsset boldFont)
    {
        string lang = LocalizationManager.instance.ActiveLanguage;

        switch (lang)
        {
            case "English":
                normalFont = EnglishRegular;
                boldFont = EnglishBold;
                break;

            case "Hindi":
            case "Marathi":
                normalFont = DevanagariRegular;
                boldFont = DevanagariBold;
                break;

            case "Gujarati":
                normalFont = GujaratiRegular;
                boldFont = GujaratiBold;
                break;

            case "Telugu":
                normalFont = TeluguRegular;
                boldFont = TeluguBold;
                break;
            case "Odia":
                normalFont = OdiaRegular;
                boldFont = OdiaBold;
                break;

            default:
                normalFont = EnglishRegular;
                boldFont = EnglishBold;
                break;
        }
    }


    public UnityEvent<bool> OnClickLabel;
   // public Button _quizButton;
   // public Button _activityButton;

    private Button currentSelectedButton;
    void UpdateButtonFonts(Button clickedButton)
    {
        GetFontsByLanguage(out TMP_FontAsset normalFont, out TMP_FontAsset boldFont);

        // Introduction always normal
        _introductionButton.transform.GetChild(0)
            .GetComponent<TMP_Text>().font = normalFont;

        if (clickedButton == _introductionButton)
        {
            currentSelectedButton = null;
            ResetAllButtonsVisual();
            return;
        }

        currentSelectedButton = clickedButton;

        Button[] selectableButtons =
        {
        _quizButton,
        _labelButton,
      //  _practiceButton,
        _activityButton,
        _observation,
     //   _summaryButton
      _introductionButton,
    };

        // All normal first
        foreach (Button btn in selectableButtons)
        {
            btn.image.sprite = ButtonSprites[0];
            btn.transform.GetChild(0)
                .GetComponent<TMP_Text>().font = normalFont;
        }

        // Selected Bold
        if (currentSelectedButton != null)
        {
            currentSelectedButton.image.sprite = ButtonSprites[1];
            currentSelectedButton.transform.GetChild(0)
                .GetComponent<TMP_Text>().font = boldFont;
        }
    }


    void ResetAllButtonsVisual()
    {
        GetFontsByLanguage(out TMP_FontAsset normalFont, out _);

        Button[] allButtons =
        {
        _quizButton,
        _labelButton,
       // _practiceButton,
        _activityButton,
        _observation,
    _introductionButton,
    };

        foreach (Button btn in allButtons)
        {
            btn.image.sprite = ButtonSprites[0];
            btn.transform.GetChild(0)
                .GetComponent<TMP_Text>().font = normalFont;
        }
    }



    public void OnLanguageChanged()
    {
        UpdateButtonFonts(currentSelectedButton);
    }
}
