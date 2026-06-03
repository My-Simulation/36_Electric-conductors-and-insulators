using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static QuizManager;

public class Menu_LOR : MonoBehaviour, IMenu
{
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] Sprite[] MenuSprites;

    [SerializeField] Button _menuButton;
    [SerializeField] Button _introductionButton;
    [SerializeField] Button _labelButton;
    [SerializeField] Button _activityButton;
    [SerializeField] Button _quizButton;
    public Button MenuButton { get => _menuButton; set => _menuButton = value; }
    public Button IntroductionButton { get => _introductionButton; set => _introductionButton = value; }
    public Button LabelButton { get => _labelButton; set => _labelButton = value; }
    public Button ActivityButton { get => _activityButton; set => _activityButton = value; }
    public Button QuizButton { get => _quizButton; set => _quizButton = value; }

    public List<Button> AllButtons = new List<Button>();

    void Start()
    {
        MenuButton.onClick.AddListener(OnClick_MenuButton);
        IntroductionButton.onClick.AddListener(OnClick_IntroductionButton);
        ActivityButton.onClick.AddListener(OnClick_ActivityButton);
        QuizButton.onClick.AddListener(OnClick_QuizButton);
        if(NumericalButton != null)
        {
            NumericalButton.onClick.AddListener(OnClick_NumericalsButton);
        }
        AllButtons.Add(IntroductionButton);
        AllButtons.Add(ActivityButton);
        AllButtons.Add(QuizButton);
        if(NumericalButton != null)
        {
            AllButtons.Add(NumericalButton);
        }
        //Find and assign your activity from here
        Activity = FindObjectOfType<Activity_LOR>();
        if(SceneManager.GetActiveScene().name == "Simulation_TTO")
        {
            Activity = FindObjectOfType<Activity_TTO>();
        }
        else if(SceneManager.GetActiveScene().name == "Simulation_KE")
        {
            Activity = FindObjectOfType<Activity_KE>();
        }
    }

    #region ResetRegion
    public void ResetOthers(Button btn)
    {
        foreach(var b in AllButtons)
        {
            if(b != btn)
            {
                if(b.GetComponent<Image>().sprite == ButtonSprites[1])
                {
                    //we need to reset this part and then move forward
                    if(b == IntroductionButton)
                    {
                        IntroductionPanel.SetActive(false);
                    }
                    else if(b == ActivityButton)
                    {
                        Activity.ResetActivity();
                    }
                    else if(b == QuizButton || b == NumericalButton)
                    {
                        QuizPanel.SetActive(false);
                    }
                    b.GetComponent<Image>().sprite = ButtonSprites[0];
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
        }
        else
        {
            ActivityButton.GetComponent<Image>().sprite = ButtonSprites[0];
            Activity.ResetActivity();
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
            if(SceneManager.GetActiveScene().name == "Simulation_KE")
            {
                AudioManager.instance.Play(3);
            }
            else
            {
                AudioManager.instance.Play(1);
            }
        }
        else
        {
            IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
            IntroductionPanel.SetActive(false);
        }
    }

    public void OnClick_LabelButton()
    {
        //Not available in this simulation.
    }

    [SerializeField] GameObject EssentialsPanel;
    public void OnClick_MenuButton()
    {
        if(MenuButton.GetComponent<Image>().sprite == MenuSprites[0])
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
            QuizPanel.GetComponent<QuizManager>().Initialize(QuizQuestions,null);
            AudioManager.instance.Play(7);
        }
        else
        {
            QuizPanel.SetActive(false);
            QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
        }
    }

    public Button NumericalButton;
    public List<Question> NumericalQuestions;
    public void OnClick_NumericalsButton()
    {
        OnClick_MenuButton();
        ResetOthers(NumericalButton);
        if (NumericalButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            NumericalButton.GetComponent<Image>().sprite = ButtonSprites[1];

            //Do the actual thing here
            QuizPanel.SetActive(true);
            QuizPanel.GetComponent<QuizManager>().Initialize(NumericalQuestions, null);
            AudioManager.instance.Play(4);
        }
        else
        {
            QuizPanel.SetActive(false);
            NumericalButton.GetComponent<Image>().sprite = ButtonSprites[0];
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
    public List<Question> HookQuestion;
    public void WelcomeAudio()
    {
        StartCoroutine(PlayWelcomeAudio());
    }
    IEnumerator PlayWelcomeAudio()
    {
        yield return new WaitForSeconds(2);
        if(HookQuestion.Count != 0)
        {
            //This is special case starting from KE for Hook activity
            QuizPanel.SetActive(true);
            QuizPanel.GetComponent<QuizManager>().Initialize(HookQuestion,OnHookQuestionAnswered);
        }
        AudioManager.instance.Play(0);
    }
    void OnHookQuestionAnswered()
    {
        AudioManager.instance.Play(1);
        float length = AudioManager.instance.sounds[1].clip.length;
        Invoke(nameof(PlayWelcomeLate), length);
    }
    void PlayWelcomeLate()
    {
        AudioManager.instance.Play(2);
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
