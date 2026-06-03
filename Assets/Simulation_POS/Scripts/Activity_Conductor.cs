using System.Collections;
using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using static QuizManager;
using System.Collections.Generic;

public class Activity_Conductor : MonoBehaviour, IActivity
{
    #region Public Variables
    [Header("UI Components")]
    public GameObject customDropdownButton; // Button to toggle the options panel
    public TMP_Text dropdownButtonText;     // Child TMP_Text of the custom dropdown button
    public GameObject optionsPanel;         // Panel with buttons for each object
    public GameObject instructionParent;    // Parent GameObject for instruction text
    public TMP_Text instructionText;        // Text to display instructions (child of instructionParent)
    public GameObject QuizPanel;            // Panel for quiz display
    public GameObject observationPanel;     // Panel for observation text
    public TMP_Text observationHeadingText; // Text for observation heading (selected object name)
    public TMP_Text observationText;        // Text component in observation panel
    public Button observationOKButton;      // OK button in observation panel
    public GameObject arrow;                // Arrow GameObject for key click (uses OnMouseDown)

    [Header("Sprites for Buttons")]
    public Sprite selectedSprite;           // Sprite for selected button
    public Sprite deselectedSprite;         // Sprite for deselected button

    [Header("Circuit Components")]
    public GameObject[] objects;            // Array of objects (e.g., Thermocol Plate, Copper Wire)
    public string[] headingText;
    public GameObject probe;                // Probe GameObject with wire first anim
    public Animator probeAnimator;          // Animator for probe (Idle and StartAnim states)
    public Animator keyAnimator;            // Animator for key (Idle and close states)
    public Light bulbLight;                 // Bulb light component
    public GameObject currentFlow;          // Current flow visual effect
    public GameObject circleLight;          // Circle light GameObject (on at start)
    public GameObject wood;                 // Wood GameObject (off at start)

    [Header("Questions")]
    public List<Question> Question1OnThermocolPlate;  // Thermocol Plate (index 0)
    public List<Question> Question1OnJuteString;      // Jute String (index 1)
    public List<Question> Question1OnWoodenCork;      // Wooden Cork (index 4)
    public List<Question> Question1OnRubberBall;      // Rubber Ball (index 6)
    public List<Question> Question1OnPaperStraw;      // Paper Straw (index 8)

    [Header("Text and Voice-Overs")]
    public string initialText = "Choose any objects";

    public string keyText = "Click on the switch to complete the circuit.";
  
    public int initialVO = 0;
 
    public int keyVO = 2;
  

    [Header("Observation Texts")]
    public string[] observationTexts = new string[]
    {
        "Thermocol is an insulator.\nIt does not allow current to pass through it, so the bulb does not glow.", // Thermocol Plate
        "Jute is a poor conductor of electricity.\nHence, it does not allow current to pass through it and the bulb does not glow.", // Jute string
        "A butter knife, being metal, is a good conductor.\nIt allows current to pass through, so the bulb glows.", // Butter knife
        "Copper wire is an excellent conductor.\nIt allows current to flow easily, causing the bulb to glow.", // Copper Wire
        "Wooden cork is an insulator.\nIt prevents current from flowing, so the bulb remains off.", // Wooden cork
        "Gold is a highly conductive metal.\nIt allows current to pass through, lighting the bulb.", // Gold Coin
        "Rubber is a strong insulator.\nIt blocks current flow, so the bulb does not glow.", // Rubber ball
        "Graphite is a conductor.\nIt allows current to pass through, making the bulb glow.", // Graphite pencil
        "Paper straw is an insulator.\nIt does not conduct electricity, so the bulb stays off." // Paper straw
    };


    private void Start()
    {
       // customDropdownButton.GetComponent<Button>().onClick.AddListener(ToggleOptionsPanel);
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i; // Capture the index for the lambda
            optionButtons[i].onClick.AddListener(() => SelectObject(index));
        }
    }
    #endregion

    #region Private Variables
    private int currentObjectIndex = -1;    // Tracks the selected object
    private bool isKeyClickable = false;    // Flag to enable key interaction
    private readonly bool[] isConductor = new bool[] // Array to define conductor/insulator
    {
        false, // Thermocol Plate
        false, // Jute string
        true,  // Butter knife
        true,  // Copper Wire
        false, // Wooden cork
        true,  // Gold Coin
        false, // Rubber ball
        true,  // Graphite pencil
        false  // Paper straw
    };
    public Button[] optionButtons;         // Array to store the 9 buttons in optionsPanel
    #endregion

    #region IActivity Implementation
    public void StartActivity()
    {
        
        // Add listener to the custom dropdown button
       // customDropdownButton.GetComponent<Button>().onClick.AddListener(ToggleOptionsPanel);
        // Add listener to observation OK button
        observationOKButton.onClick.AddListener(OnObservationOKClicked);
        // Initialize the option buttons array
        optionButtons = optionsPanel.GetComponentsInChildren<Button>();
        // Add listeners to option buttons
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i; // Capture the index for the lambda
            optionButtons[i].onClick.AddListener(() => SelectObject(index));
        }
        // Initialize the activity
        ResetActivity();
        // Set initial text and voice-over
        instructionText.text = initialText;
        instructionParent.SetActive(true); // Enable instruction parent at start
        dropdownButtonText.text = "Select"; // Set default text
        AudioManager.instance.Play(initialVO);
        // Ensure probe and key start in Idle state, circleLight on, wood off
        probe.SetActive(true);
        probeAnimator.Play("Idle");
        keyAnimator.Play("Idle");
        circleLight.SetActive(true);
        wood.SetActive(false);
        customDropdownButton.SetActive(true);
    }

    public void ResetActivity()
    {
        // Full reset for activity start
        foreach (var obj in objects)
        {
            obj.SetActive(false);
        }
        probeAnimator.Rebind(); // Reset probe animation
        probeAnimator.Play("Idle"); // Set to Idle state
        keyAnimator.Rebind();   // Reset key animation
        keyAnimator.Play("Idle"); // Set to Idle state
        bulbLight.enabled = false;
        currentFlow.SetActive(false);
        optionsPanel.SetActive(false);
        QuizPanel.SetActive(false);
        observationPanel.SetActive(false);
        arrow.SetActive(false); // Disable arrow at start
        circleLight.SetActive(true); // Circle light on
        wood.SetActive(false);       // Wood off
        currentObjectIndex = -1;
        isKeyClickable = false;
        StopAllCoroutines();
        dropdownButtonText.text = "Select"; // Reset text to "Select"
        instructionParent.SetActive(false); // Disable instruction parent on reset
        ResetButtonSprites(); // Reset all button sprites to deselected
        customDropdownButton.SetActive(false);
       // arrowDropdown.transform.rotation = Quaternion.Euler(0, 0, 180);
    }
    #endregion
    public GameObject arrowDropdown;
    #region Custom Dropdown Handling
    void ToggleOptionsPanel()
    {
        // Toggle the options panel on or off
        bool isPanelActive = optionsPanel.activeSelf;
        optionsPanel.SetActive(!isPanelActive);

        float currentZRotation = arrowDropdown.transform.rotation.eulerAngles.z;
        float newZRotation = (currentZRotation == 180f) ? 0f : 180f;
        arrowDropdown.transform.rotation = Quaternion.Euler(0, 0, newZRotation);
    }

    public void SelectObject(int index)
    {
        // Reset for new selection
        ResetForNewSelection();
        currentObjectIndex = index;
        Debug.Log(currentObjectIndex);
        ActivateObject(index);
        // Update the dropdown button text to match the selected button's child text
      //  dropdownButtonText.text = optionButtons[index].GetComponentInChildren<TMP_Text>().text;
        dropdownButtonText.text = headingText[index];
        // Update button sprites
        UpdateButtonSprites(index);
        // Hide the options panel after selection
        optionsPanel.SetActive(false);
       
    }
    #endregion

    #region Object Activation and Probe Animation
    void ActivateObject(int index)
    {
        // Activate the selected object
        objects[index].SetActive(true);
        // Update text and play voice-over
       // instructionText.text = objectText;
        instructionParent.SetActive(false); // Enable instruction parent when text is used
      //  AudioManager.instance.Play(objectVO);
        // Toggle circleLight off and wood on
        circleLight.SetActive(false);
        wood.SetActive(true);
        // Start probe animation after a delay
        StartCoroutine(PlayProbeAnimationWithDelay());
    }

    IEnumerator PlayProbeAnimationWithDelay()
    {
        yield return new WaitForSeconds(2f); // Delay before probes move
        probeAnimator.Play("StartAnim"); // Play StartAnim for probe
        yield return new WaitForSeconds(3f); // Wait for animation to finish
        // Enable key interaction via arrow
        instructionText.text = keyText;
        instructionParent.SetActive(true); // Enable instruction parent when text is used
        AudioManager.instance.Play(keyVO);
        arrow.SetActive(true); // Enable arrow for clicking
        isKeyClickable = true;
    }
    #endregion

    #region Key Interaction
    public void ArrowClicked() // Called from OnMouseDown script on arrow
    {
        if (!isKeyClickable) return;

        // Disable arrow and further clicks
        isKeyClickable = false;
        arrow.SetActive(false);
        // Play key animation
        keyAnimator.Play("close");
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();
        // Check if the object is a conductor or insulator
        if (isConductor[currentObjectIndex])
        {
            // Conductor: Current flows, bulb glows
            currentFlow.SetActive(true);
            bulbLight.enabled = true;
            //instructionText.text = conductorText;
            instructionParent.SetActive(false); // Enable instruction parent when text is used
          //  AudioManager.instance.Play(conductorVO);
        }
        else
        {
            // Insulator: No current, bulb off
            currentFlow.SetActive(false);
            bulbLight.enabled = false;
          //  instructionText.text = insulatorText;
          //  instructionParent.SetActive(true); // Enable instruction parent when text is used
          //  AudioManager.instance.Play(insulatorVO);
        }

        // Check if there's a question and proceed accordingly
        StartCoroutine(NextStepAfterDelay());
    }

    IEnumerator NextStepAfterDelay()
    {
        yield return new WaitForSeconds(1f); // Small delay before next step

        // Check if the current object has a question
        bool hasQuestion = false;
        List<Question> questionList = null;

        switch (currentObjectIndex)
        {
            case 0: // Thermocol Plate
                if (Question1OnThermocolPlate != null && Question1OnThermocolPlate.Count > 0)
                {
                    hasQuestion = true;
                    questionList = Question1OnThermocolPlate;
                }
                break;
            case 1: // Jute String
                if (Question1OnJuteString != null && Question1OnJuteString.Count > 0)
                {
                    hasQuestion = true;
                    questionList = Question1OnJuteString;
                }
                break;
            case 4: // Wooden Cork
                if (Question1OnWoodenCork != null && Question1OnWoodenCork.Count > 0)
                {
                    hasQuestion = true;
                    questionList = Question1OnWoodenCork;
                }
                break;
            case 6: // Rubber Ball
                if (Question1OnRubberBall != null && Question1OnRubberBall.Count > 0)
                {
                    hasQuestion = true;
                    questionList = Question1OnRubberBall;
                }
                break;
            case 8: // Paper Straw
                if (Question1OnPaperStraw != null && Question1OnPaperStraw.Count > 0)
                {
                    hasQuestion = true;
                    questionList = Question1OnPaperStraw;
                }
                break;
        }

        // Decide the next step based on whether there's a question
        if (hasQuestion)
        {
            instructionParent.SetActive(false); // Disable instruction parent during quiz
            DisplayQuestion(questionList, OnQuizFinished);
        }
        else
        {
            instructionParent.SetActive(false); // Disable instruction parent before observation
            ShowObservation();
        }
    }
    #endregion

    #region Quiz Handling
    private void DisplayQuestion(List<Question> questionList, Action onFinish)
    {
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(questionList, onFinish);
    }

    void OnQuizFinished()
    {
        // Called when quiz is finished
        QuizPanel.SetActive(false);
        instructionParent.SetActive(false); // Keep instruction parent off after quiz
        ShowObservation();
    }
    #endregion

    #region Observation Handling
    void ShowObservation()
    {
        Debug.Log(currentObjectIndex + "in Observation");
        // Set observation heading to the selected object name
       // observationHeadingText.text = dropdownButtonText.text ;
        observationHeadingText.text = headingText[currentObjectIndex];
        //  observationHeadingText.fontStyle = FontStyles.Bold;
        // observationHeadingText.GetComponent<GetTranslation>().
        // Set observation text based on current object index and show panel
        observationPanel.SetActive(true);
        observationText.text = observationTexts[currentObjectIndex];
    }

    void OnObservationOKClicked()
    {
        // Hide observation panel, reset probe and key to Idle, and reset for next selection
        observationPanel.SetActive(false);
        instructionText.text = initialText;
       // instructionParent.SetActive(true); // Enable instruction parent for completion text
      //  AudioManager.instance.Play(completionVO);
        probeAnimator.Play("Idle"); // Set probe back to Idle state
        keyAnimator.Play("Idle");   // Set key back to Idle state
        ResetForNewSelection();
        AudioManager.instance.Play(initialVO);
    }
    #endregion

    #region Reset Functions
    void ResetForNewSelection()
    {
        // Reset for a new object selection
        foreach (var obj in objects)
        {
            obj.SetActive(false);
        }
        probeAnimator.Rebind(); // Reset probe animation
        probeAnimator.Play("Idle"); // Set to Idle state
        keyAnimator.Rebind();   // Reset key animation
        keyAnimator.Play("Idle"); // Set to Idle state
        bulbLight.enabled = false;
        currentFlow.SetActive(false);
        QuizPanel.SetActive(false);
        observationPanel.SetActive(false);
        arrow.SetActive(false); // Disable arrow
        circleLight.SetActive(true); // Circle light on
        wood.SetActive(false);       // Wood off
        isKeyClickable = false;
        StopAllCoroutines();
        dropdownButtonText.text = "Select"; // Reset text to "Select"
        instructionParent.SetActive(true); // Enable instruction parent on reset (changed from false)
        ResetButtonSprites(); // Reset all button sprites to deselected
    }
    #endregion

    #region Sprite Handling
    void UpdateButtonSprites(int selectedIndex)
    {
        // Set all buttons to deselected sprite, then set the selected one to selected sprite
        for (int i = 0; i < optionButtons.Length; i++)
        {
            Image buttonImage = optionButtons[i].GetComponent<Image>();
            if (i == selectedIndex)
            {
                buttonImage.sprite = selectedSprite; // Selected button
            }
            else
            {
                buttonImage.sprite = deselectedSprite; // Deselected buttons
            }
        }
    }

    void ResetButtonSprites()
    {
        // Reset all button sprites to deselected
        if (optionButtons != null)
        {
            foreach (Button button in optionButtons)
            {
                button.GetComponent<Image>().sprite = deselectedSprite;
            }
        }
    }
    #endregion
}