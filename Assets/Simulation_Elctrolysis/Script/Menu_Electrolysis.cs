using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static QuizManager;

public class Menu_Electrolysis : MonoBehaviour, IMenu
{
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] Sprite[] MenuSprites;

    [SerializeField] Button _menuButton;
    [SerializeField] Button _introductionButton;
    [SerializeField] Button _labelButton;
    [SerializeField] Button _activityButton;
    [SerializeField] Button _quizButton;
    [SerializeField] Button _dragAndDrop;
    [SerializeField] GameObject[] DragItems;
    public Button MenuButton { get => _menuButton; set => _menuButton = value; }
    public Button IntroductionButton { get => _introductionButton; set => _introductionButton = value; }
    public Button LabelButton { get => _labelButton; set => _labelButton = value; }
    public Button ActivityButton { get => _activityButton; set => _activityButton = value; }
    public Button QuizButton { get => _quizButton; set => _quizButton = value; }
    public Button DragAndDropButton { get => _dragAndDrop; set => _dragAndDrop = value; }

    public List<Button> AllButtons = new List<Button>();

    void Start()
    {
        MenuButton.onClick.AddListener(OnClick_MenuButton);
        IntroductionButton.onClick.AddListener(OnClick_IntroductionButton);
        ActivityButton.onClick.AddListener(OnClick_ActivityButton);
        QuizButton.onClick.AddListener(OnClick_QuizButton);
        LabelButton.onClick.AddListener(OnClick_LabelButton);
        _audioButton.onClick.AddListener(OnClick_AudioButton);
        _dragAndDrop.onClick.AddListener(OnClick_DragAndDrop);
        AllButtons.Add(IntroductionButton);
        AllButtons.Add(ActivityButton);
        AllButtons.Add(QuizButton);
        AllButtons.Add(LabelButton);
        AllButtons.Add(DragAndDropButton);
        
        //Find and assign your activity from here
        Activity = FindObjectOfType<Activity_Electrolysis>();
      
    }
    public void OnContinueButton()
    {
        IntroductionButton.transform.GetChild(0).GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Normal;
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
    }
    public GameObject[] Labels;
    public bool isDragButtonOn;
    #region ResetRegion
    public void ResetOthers(Button btn)
    {
        QuizPanel.SetActive(false);
        DragAndDropLabelsHolder.SetActive(false);
        DragAndDropPanel.SetActive(false);
       // TipsManager.instance.ResetAllLabels();
      //  CameraFocusManager.Instance.enabled = false;
       // CameraController_LOR.instance.enabled = true;
        CameraController_LOR.instance.ResetFocus();
        rexofCathodetext.SetActive(false);
        rexofAnodetext.SetActive(false);
        //  ResetActivity();

        isDragButtonOn = false;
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
                    }
                    else if (b == ActivityButton)
                    {
                        Activity.ResetActivity();
                    }
                    else if (b == QuizButton)
                    {
                        QuizPanel.SetActive(false);
                    }
                    else if(b == LabelButton)
                    {
                        // LabelsHolder.SetActive(false);
                        foreach (var label in Labels)
                        {
                            label.GetComponent<CanvasGroup>().alpha = 0;
                            label.GetComponent<CanvasGroup>().interactable = false;
                            label.GetComponent<LineRenderer>().enabled = false;
                            label.transform.GetChild(1).gameObject.SetActive(false);
                        }
                        CameraController_LOR.instance.ResetFocus();
                    }
                    else if (b == DragAndDropButton)
                    {
                        DragAndDropPanel.SetActive(false);
                        DragAndDropLabelsHolder.SetActive(false);
                        EquationAnalyzer[] drag = FindObjectsOfType<EquationAnalyzer>();
                        if(drag != null)
                        {
                            foreach(var d in drag)
                            {
                                d.ResetState();
                            }
                        }
                    }
                    b.GetComponent<Image>().sprite = ButtonSprites[0];
                    b.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Normal;
                    CameraController_LOR.instance.ResetFocus();
                }
            }
        }
    }
    #endregion

    #region Button Clicks
    public IActivity Activity;
    public void OnClick_ActivityButton()
    {
        OnClick_MenuButton();
        ResetOthers(ActivityButton);
        if (ActivityButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            ActivityButton.GetComponent<Image>().sprite = ButtonSprites[1];
            //Do the actual thing here
            Activity.StartActivity();
            AudioManager.instance.Play(2);
            ActivityButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
           // ActivityButton.GetComponent<Image>().sprite = ButtonSprites[0];
            Activity.ResetActivity();
            Activity.StartActivity();
            AudioManager.instance.Play(2);
            ActivityButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }

    }

    public GameObject IntroductionPanel;
    public void OnClick_IntroductionButton()
    {
        OnClick_MenuButton();
        ResetOthers(IntroductionButton);
        if (IntroductionButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[1];
            //Do the actual thing here
            IntroductionPanel.SetActive(true);
            AudioManager.instance.Play(1);
            IntroductionButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
           // IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
            IntroductionPanel.SetActive(false);
            IntroductionPanel.SetActive(true);
            AudioManager.instance.Play(1);
            IntroductionButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
    }
    public GameObject LabelsHolder;
    public void OnClick_LabelButton()
    {
        ResetOthers(LabelButton);
        OnClick_MenuButton();
        if (LabelButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            LabelButton.GetComponent<Image>().sprite = ButtonSprites[1];

            //Do the actual thing here
            // LabelsHolder.SetActive(true);
            foreach (var label in Labels)
            {
                label.GetComponent<CanvasGroup>().alpha = 1;
                label.GetComponent<CanvasGroup>().interactable = true;
                label.GetComponent<LineRenderer>().enabled = true;
                label.transform.GetChild(1).gameObject.SetActive(true);
            }
            AudioManager.instance.Play(6);
            LabelButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
            //LabelButton.GetComponent<Image>().sprite = ButtonSprites[0];
          //  LabelsHolder.SetActive(false);
           // LabelsHolder.SetActive(true);
            CameraController_LOR.instance.ResetFocus();
            foreach (var label in Labels)
            {
                label.GetComponent<CanvasGroup>().alpha = 1;
                label.GetComponent<CanvasGroup>().interactable = true;
                label.GetComponent<LineRenderer>().enabled = true;
                label.transform.GetChild(1).gameObject.SetActive(true);
            }
            /// LabelsHolder.SetActive(true);
            AudioManager.instance.Play(6);
            LabelButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;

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
    public List<Question> QuizQuestions;
    public GameObject QuizPanel;
    public void OnClick_QuizButton()
    {
        OnClick_MenuButton();
        ResetOthers(QuizButton);
        if (QuizButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            QuizButton.GetComponent<Image>().sprite = ButtonSprites[1];

            //Do the actual thing here
            QuizPanel.SetActive(true);
            QuizPanel.GetComponent<QuizManager>().Initialize(QuizQuestions, null);
            AudioManager.instance.Play(3);
            QuizButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
            QuizPanel.SetActive(false);
          //  QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
            QuizPanel.SetActive(true);
            QuizPanel.GetComponent<QuizManager>().Initialize(QuizQuestions, null);
            AudioManager.instance.Play(3);
            QuizButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
    }


    public GameObject DragAndDropPanel;
    public GameObject DragAndDropLabelsHolder;

    public GameObject rexofCathodetext;
    public GameObject rexofAnodetext;
    public void OnClick_DragAndDrop()
    {
        OnClick_MenuButton();
        ResetOthers(DragAndDropButton);
        rexofCathodetext.SetActive(true);
        rexofAnodetext.SetActive(false);
        if (DragAndDropButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            DragAndDropButton.GetComponent<Image>().sprite = ButtonSprites[1];
           
            
            //Do the actual thing here
            DragAndDropPanel.SetActive(true);
           // DragAndDropLabelsHolder.SetActive(true);
            AudioManager.instance.Play(11);
            DragAndDropButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;

            foreach(var items in DragItems)
            {
                items.SetActive(true);
                items.GetComponent<CanvasGroup>().blocksRaycasts = true;
            }
        }
        else
        {
           
            DragAndDropPanel.SetActive(true);
           // DragAndDropLabelsHolder.SetActive(true);
            //  QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
            // QuizPanel.SetActive(true);
            AudioManager.instance.Play(11);
            DragAndDropButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
            foreach (var items in DragItems)
            {
                items.SetActive(true);
                items.GetComponent<CanvasGroup>().blocksRaycasts = true;
            }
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

    public List<Question> HookQuestion_1;
    public List<Question> HookQuestion_2;

    IEnumerator PlayWelcomeAudio()
    {
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
       //Let do the hook activity here.
       yield return new WaitForSeconds(1);
       // QuizPanel.SetActive(true);
       // QuizPanel.GetComponent<QuizManager>().Initialize(HookQuestion_1, HookQuiz_1_Completed);

        yield return new WaitForSeconds(1);
        AudioManager.instance.Play(0);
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
            _audioButton.GetComponent<Hover>().enabled = true;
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
}
