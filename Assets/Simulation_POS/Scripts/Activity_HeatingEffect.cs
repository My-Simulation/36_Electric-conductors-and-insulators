

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static QuizManager;

public class Activity_HeatingEffect : MonoBehaviour, IActivity
{
    // Enum to represent the wire materials
    public enum WireMaterial
    {
        Nichrome,
        Aluminium,
        Copper,
        Tungsten
    }

    #region UI Elements
    [Header("UI Elements")]
    public Button selectWireButton;              // Button to toggle material selection panel
    public GameObject materialPanel;             // Panel with material options
    public Button nichromeButton;                // Button for Nichrome
    public Button aluminiumButton;               // Button for Aluminium
    public Button copperButton;                  // Button for Copper
    public Button tungstenButton;                // Button for Tungsten
    public TextMeshProUGUI selectWireButtonText;
    public Sprite selectedSprite;                // Sprite for selected button
    public Sprite defaultSprite;

    public Slider lengthSlider;                  // Slider for wire length (10, 20, 30, 40 cm)
    public TextMeshProUGUI lengthText;           // Text displaying length value
    public Slider thicknessSlider;               // Slider for wire thickness (2, 3, 4, 5 mm)
    public TextMeshProUGUI thicknessText;        // Text displaying thickness value
    public Slider voltageSlider;                 // Slider for voltage (1.5, 3, 4.5 V)
    public TextMeshProUGUI voltageText;          // Text displaying voltage value

    public GameObject arrow;                     // Arrow guiding user to the switch
    public GameObject arrow1;                    // Arrow guiding user to the switch
    public GameObject quizPanel;                 // Panel for quiz display
    public GameObject instructionParent;         // Parent GameObject for instruction UI
    public TextMeshProUGUI instructionText;      // Text for itext1, itext2, itext3
    public GameObject SliderParent;
    #endregion

    #region Simulation Objects
    [Header("Simulation Objects")]
    public GameObject[] wireSegments;            // Array of wire segments for lengths: 0=10cm, 1=20cm, 2=30cm, 3=40cm

    [Header("Materials - Unheated")]
    public Material nichromeMaterial;            // Material for Nichrome wire (unheated)
    public Material aluminiumMaterial;           // Material for Aluminium wire (unheated)
    public Material copperMaterial;              // Material for Copper wire (unheated)
    public Material tungstenMaterial;            // Material for Tungsten wire (unheated)
    public Material defaultMaterial;             // Default material (white wire)
    public Material heatedMaterial;              // Generic heated material (used as fallback)

    [Header("Materials - Heated")]
    public Material nichromeHeatedMaterial;      // Heated material for Nichrome (strongest glow)
    public Material aluminiumHeatedMaterial;     // Heated material for Aluminium
    public Material copperHeatedMaterial;        // Heated material for Copper
    public Material tungstenHeatedMaterial;      // Heated material for Tungsten (weakest glow)

    [Header("Battery Cells")]
    public GameObject[] cells;                   // Array of battery cells: 0=1.5V, 1=3V, 2=4.5V

    [Header("Switch")]
    public Animator switchAnimator;              // Animator for the switch
    public string animationName = "key";         // Animation clip name for switch movement (black part moves down)

    [Header("Particles")]
    public GameObject particleParent;            // Parent GameObject containing all particle systems (glowing circles)

    [Header("Candle")]
    public SkinnedMeshRenderer candleRenderer;   // Renderer for the candle to adjust blend shape for wax melting
    public int blendShapeIndex = 0;              // Index of the blend shape for wax melting
    #endregion

    public GameObject target;

    #region Quiz Data
    [Header("Quiz Questions")]
    public List<Question> Question1OnNichrome;   // Quiz questions for Nichrome
    public List<Question> Question1OnAluminium;  // Quiz questions for Aluminium
    public List<Question> Question1OnCopper;     // Quiz questions for Copper
    public List<Question> Question1OnTungsten;   // Quiz questions for Tungsten
    #endregion

    #region Private Variables
    private WireMaterial? selectedMaterial = null; // Currently selected material (null if none)
    private bool hasSlidersChanged = false;        // Flag to track if sliders have been adjusted
    private AudioManager audioManager;             // Reference to AudioManager for playing sounds
    private Transform[] particleChildren;          // Cache of particle children for voltage-based control
    private Material currentUnheatedMaterial;      // Track the current unheated material
    #endregion

    #region Unity Lifecycle
    void Start()
    {
        // Initialize the simulation

        selectWireButton.gameObject.SetActive(true);
        // Set up button listeners
      //  selectWireButton.onClick.AddListener(ToggleMaterialPanel);
        nichromeButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Nichrome));
        aluminiumButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Aluminium));
        copperButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Copper));
        tungstenButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Tungsten));

        // Set up slider listeners for real-time updates
        lengthSlider.onValueChanged.AddListener(delegate { OnSliderChanged(); });
        thicknessSlider.onValueChanged.AddListener(delegate { OnSliderChanged(); });
        voltageSlider.onValueChanged.AddListener(delegate { OnSliderChanged(); });
        nichromeButton.GetComponent<Image>().sprite = defaultSprite;
        aluminiumButton.GetComponent<Image>().sprite = defaultSprite;
        copperButton.GetComponent<Image>().sprite = defaultSprite;
        tungstenButton.GetComponent<Image>().sprite = defaultSprite;

        // Ensure sliders are interactable for dragging


        // Cache particle children for voltage-based control
        particleChildren = new Transform[particleParent.transform.childCount];
        for (int i = 0; i < particleParent.transform.childCount; i++)
        {
            particleChildren[i] = particleParent.transform.GetChild(i);
        }

        // Get AudioManager instance
        audioManager = AudioManager.instance;
    }
    #endregion

    #region Core Functionality
    /// <summary>
    /// Starts the activity by enabling the select wire button.
    /// </summary>
    public void StartActivity()
    {
        selectWireButton.gameObject.SetActive(true);
        instructionParent.SetActive(true);
        instructionText.text = "Select the type of material for the wire.";
    //    selectWireButton.onClick.AddListener(ToggleMaterialPanel);
        nichromeButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Nichrome));
        aluminiumButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Aluminium));
        copperButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Copper));
        tungstenButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Tungsten));

        // Set up slider listeners for real-time updates
        lengthSlider.onValueChanged.AddListener(delegate { OnSliderChanged(); });
        thicknessSlider.onValueChanged.AddListener(delegate { OnSliderChanged(); });
        voltageSlider.onValueChanged.AddListener(delegate { OnSliderChanged(); });
        nichromeButton.GetComponent<Image>().sprite = defaultSprite;
        aluminiumButton.GetComponent<Image>().sprite = defaultSprite;
        copperButton.GetComponent<Image>().sprite = defaultSprite;
        tungstenButton.GetComponent<Image>().sprite = defaultSprite;

        // Ensure sliders are interactable for dragging
       

        // Cache particle children for voltage-based control
        particleChildren = new Transform[particleParent.transform.childCount];
        for (int i = 0; i < particleParent.transform.childCount; i++)
        {
            particleChildren[i] = particleParent.transform.GetChild(i);
        }

        // Get AudioManager instance
        audioManager = AudioManager.instance;
        selectWireButtonText.text = "Select";
    }

    /// <summary>
    /// Resets the simulation to its initial state.
    /// </summary>
    public void ResetActivity()
    {
        notPlay = false;
        StopAllCoroutines();
        // Reset switch to idle state
        switchAnimator.Play("Idle");
        SliderParent.SetActive(false);
        // Set sliders to default values and turn them off
        lengthSlider.value = 1;   // Represents 10 cm
        thicknessSlider.value = 2; // Minimum thickness
        voltageSlider.value = 1;  // Represents 1.5 V
        lengthSlider.gameObject.SetActive(false);
        thicknessSlider.gameObject.SetActive(false);
        voltageSlider.gameObject.SetActive(false);

        
        
        // Reset wire segments to the current unheated material (or default if none selected) and activate only the first
        foreach (var segment in wireSegments)
        {
            segment.GetComponent<Renderer>().material = currentUnheatedMaterial != null ? currentUnheatedMaterial : defaultMaterial;
            segment.SetActive(false);
        }
        wireSegments[0].SetActive(true);
        nichromeButton.GetComponent<Image>().sprite = defaultSprite;
        aluminiumButton.GetComponent<Image>().sprite = defaultSprite;
        copperButton.GetComponent<Image>().sprite = defaultSprite;
        tungstenButton.GetComponent<Image>().sprite = defaultSprite;

        // Set wire blend shape to default (thickness 2 = 25)
        SetWireBlendShape(25f);

        // Activate only the first cell (1.5V)
        cells[0].SetActive(true);
        cells[1].SetActive(false);
        cells[2].SetActive(false);

        // Deactivate particles
        particleParent.SetActive(false);

        // Hide arrow and quiz panel
        arrow.SetActive(false);
        quizPanel.SetActive(false);

        // Reset candle blend shape (no melting)
        candleRenderer.SetBlendShapeWeight(blendShapeIndex, 0f);

        // Close material panel
        materialPanel.SetActive(false);

        // Disable select wire button
        selectWireButton.gameObject.SetActive(false);
        OffDropDown();
        drop = 0;
        // Clear selected material and flags
        selectedMaterial = null;
        heatedMaterial = null;
        hasSlidersChanged = false;
        selectWireButtonText.text = "Select";
        // Show instruction text and parent
        instructionParent.SetActive(false);
        instructionText.text = "Select the type of material for the wire.";
        foreach (var segment in wireSegments)
        {
            segment.GetComponent<Renderer>().material =  defaultMaterial;
         //   segment.SetActive(false);
        }
    }

    /// <summary>
    /// Toggles the material selection panel on and off.
    /// </summary>
    ///
    public void OnDropDown()
    {
        materialPanel.SetActive(true);
    }

    public void OffDropDown()
    {
        materialPanel.SetActive(false);
    }

    int drop = 0;
    public void ToggleMaterialPanel()
    {

        if(drop == 0)
        {
            drop = 1;
            OnDropDown();
        }
        else {
            drop = 0;
            OffDropDown();
        }
        //materialPanel.SetActive(!materialPanel.activeSelf);
        //if (!materialPanel.activeSelf)
        //{
        //    instructionParent.SetActive(true);

        //}
        
    }

    /// <summary>
    /// Selects a wire material and updates the simulation.
    /// </summary>
    public void SelectMaterial(WireMaterial material)
    {
        
        // Reset the simulation before selecting a new wire
        ResetActivity();
        StartActivity();
     
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();
        selectWireButton.gameObject.SetActive(true);
        
        selectedMaterial = material;
        currentUnheatedMaterial = material switch
        {
            WireMaterial.Nichrome => nichromeMaterial,
            WireMaterial.Aluminium => aluminiumMaterial,
            WireMaterial.Copper => copperMaterial,
            WireMaterial.Tungsten => tungstenMaterial,
            _ => defaultMaterial
        };
        nichromeButton.GetComponent<Image>().sprite = defaultSprite;
        aluminiumButton.GetComponent<Image>().sprite = defaultSprite;
        copperButton.GetComponent<Image>().sprite = defaultSprite;
        tungstenButton.GetComponent<Image>().sprite = defaultSprite;

        // Set the sprite of the selected wire button to selectedSprite
        switch (material)
        {
            case WireMaterial.Nichrome:
                nichromeButton.GetComponent<Image>().sprite = selectedSprite;
                break;
            case WireMaterial.Aluminium:
                aluminiumButton.GetComponent<Image>().sprite = selectedSprite;
                break;
            case WireMaterial.Copper:
                copperButton.GetComponent<Image>().sprite = selectedSprite;
                break;
            case WireMaterial.Tungsten:
                tungstenButton.GetComponent<Image>().sprite = selectedSprite;
                break;
        }
        // Apply unheated material to all wire segments
        foreach (var segment in wireSegments)
        {
            segment.GetComponent<Renderer>().material = currentUnheatedMaterial;
        }
        string materialName = material.ToString();
        selectWireButtonText.text = materialName;
        // selectWireButton.GetComponent<Image>().sprite = selectedSprite;
        Debug.Log("Selected Wire: " + material);
        SliderParent.SetActive(true);
        // Enable sliders and make them interactable
        lengthSlider.gameObject.SetActive(true);
        thicknessSlider.gameObject.SetActive(true);
        voltageSlider.gameObject.SetActive(true);
        lengthSlider.interactable = true;
        thicknessSlider.interactable = true;
        voltageSlider.interactable = true;

        // Close material panel
        materialPanel.SetActive(false);
        drop = 0;
        CameraController_LOR.instance.ResetFocus();
        // Show itext1 with VO1
        instructionParent.SetActive(true);
        instructionText.text = "Change the length, thickness, and voltage.";
        audioManager.Play(8); // Play VO1
    }
    private bool isDragging = false;
    private float lastUpdateTime = 0f;
    private const float UPDATE_DELAY = 0.05f; // Update every 50ms

    /// <summary>
    /// Handles slider value changes and updates the simulation in real-time.
    /// </summary>
    private void OnSliderChanged()
    {
        if (!hasSlidersChanged)
        {
           onswtich =  StartCoroutine(OnSliderAfter());
        }
        if (Time.time - lastUpdateTime >= UPDATE_DELAY)
        {
            UpdateSimulation();
            lastUpdateTime = Time.time;
        }
    }
    bool notPlay;

    IEnumerator OnSliderAfter() {
        hasSlidersChanged = true;
        yield return new WaitForSeconds(5f);
        
        arrow.SetActive(true);
        instructionParent.SetActive(true);
        instructionText.text = "Click on the switch to complete the circuit.";
        if (!notPlay)
        {
            notPlay = true;
            audioManager.Play(10); // Play VO2
        }
    }

    /// <summary>
    /// Updates the simulation based on current slider values in real-time.
    /// </summary>
    private void UpdateSimulation()
    {
        // Length: Map slider value (1-4) to 10-40 cm
        int lengthIndex = (int)lengthSlider.value - 1; // 0=10cm, 1=20cm, 2=30cm, 3=40cm
        int lengthValue = (lengthIndex + 1) * 10;
        lengthText.text = lengthValue.ToString();
        for (int i = 0; i < wireSegments.Length; i++)
        {
            wireSegments[i].SetActive(i <= lengthIndex);
        }

        // Thickness: Map slider value (2-5) to blend shape (25-100)
        int thicknessValue = (int)thicknessSlider.value;
        thicknessText.text = thicknessValue.ToString();
        float blendShapeValue = (thicknessValue - 2) * 25f + 25f; // 2=25, 3=50, 4=75, 5=100
        SetWireBlendShape(blendShapeValue);

        // Voltage: Map slider value (1-3) to 1.5-4.5 V
        int voltageIndex = (int)voltageSlider.value - 1; // 0=1.5V, 1=3V, 2=4.5V
        float voltageValue = 1.5f * (voltageIndex + 1);
        voltageText.text = voltageValue.ToString();
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i].SetActive(i <= voltageIndex);
        }

        // Real-time heating effect (placeholder: adjust particle intensity or color based on material and sliders)
        // Example: Higher voltage or thinner wire could increase heating (modify particle properties)
    }

    /// <summary>
    /// Sets the blend shape weight for active wire segments.
    /// </summary>
    private void SetWireBlendShape(float value)
    {
        foreach (var segment in wireSegments)
        {
            if (segment.activeSelf)
            {
                SkinnedMeshRenderer smr = segment.GetComponent<SkinnedMeshRenderer>();
                if (smr != null)
                {
                    smr.SetBlendShapeWeight(0, value); // Assuming blend shape index 0 for thickness
                }
            }
        }
    }
    public Coroutine onswtich;
    /// <summary>
    /// Called when the switch is clicked (requires arrow to be active).
    /// </summary>
    public void OnSwitchClicked()
    {
       
        if (arrow.activeSelf)
        {
            StopCoroutine(onswtich);
            switchAnimator.Play(animationName); // Black part of switch moves down
            StartCoroutine(WaitForAnimationEnd());
            instructionParent.SetActive(false);
            audioManager.StopAudioToBePlayedFromLanguageChange();
        }
    }
    #endregion

    #region Animation and Effects
    /// <summary>
    /// Waits for the switch animation to end, then triggers effects.
    /// </summary>
    private IEnumerator WaitForAnimationEnd()
    {
        yield return new WaitForSeconds(switchAnimator.GetCurrentAnimatorStateInfo(0).length);

        // Activate particle systems (small glowing circles, blue/yellowish) to show current flow
        particleParent.SetActive(true);
        AdjustParticleSpeed(voltageSlider.value);

        // Apply heated material based on selected wire
        if (selectedMaterial.HasValue)
        {
            Debug.Log($"Selected Material: {selectedMaterial.Value}");
            Material heatedMat = selectedMaterial switch
            {
                WireMaterial.Nichrome => nichromeHeatedMaterial,
                WireMaterial.Aluminium => aluminiumHeatedMaterial,
                WireMaterial.Copper => copperHeatedMaterial,
                WireMaterial.Tungsten => tungstenHeatedMaterial,
                _ => heatedMaterial // Fallback to the generic heated material if none specified
            };

            if (heatedMat != null)
            {
                Debug.Log($"Applying heated material: {heatedMat.name}");
                float voltageValue = 1.5f * ((int)voltageSlider.value);
              //  float baseIntensity = heatedMat.GetFloat("_EmissionIntensity");
              //  float adjustedIntensity = baseIntensity * (voltageValue / 1.5f); // Scale intensity with voltage
               // heatedMat.SetFloat("_EmissionIntensity", adjustedIntensity);
              //  Debug.Log($"Emission Intensity set to: {adjustedIntensity}");

                foreach (var segment in wireSegments)
                {
                    if (segment.activeSelf)
                    {
                        Renderer renderer = segment.GetComponent<Renderer>();
                        if (renderer != null)
                        {
                            Debug.Log($"Applying material to segment {segment.name}: {heatedMat.name}");
                            renderer.material = heatedMat;
                            Debug.Log($"Material after applying: {renderer.material.name}");
                        }
                        else
                        {
                            Debug.LogWarning($"Renderer not found on segment: {segment.name}");
                        }
                    }
                }
            }
            else
            {
                Debug.LogWarning("Heated material is null! Check if the heated materials are assigned in the Inspector.");
            }
        }
        else
        {
            Debug.LogWarning("No material selected! Cannot apply heated material.");
        }

        StartCoroutine(FocusCamera());

        // Simulate wax melting by setting candle blend shape to half
        candleRenderer.SetBlendShapeWeight(blendShapeIndex, 30f);
        yield return new WaitForSeconds(2);

        // Show quiz after a 2-second delay
        StartCoroutine(ShowQuizAfterDelay(2f));
    }

    IEnumerator FocusCamera()
    {
        yield return new WaitForSeconds(1);
        CameraController_LOR.instance.FocusOnChild(target.transform);
    }

    /// <summary>
    /// Adjusts the simulation speed of all particle systems under particleParent based on voltage.
    /// Also controls which particles are active based on voltage.
    /// </summary>
    private void AdjustParticleSpeed(float voltage)
    {
        ParticleSystem[] particles = particleParent.GetComponentsInChildren<ParticleSystem>();
        float speed = voltage switch
        {
            1 => 0.5f,  // 1.5V
            2 => 1.0f,  // 3V
            3 => 1.5f,  // 4.5V
            _ => 0.5f   // Default
        };

        // Control particle visibility based on voltage
        // 1.5V: All particles on
        // 3V: 10th child off
        // 4.5V: 9th and 10th children off
        for (int i = 0; i < particleChildren.Length; i++)
        {
            if (voltage == 1) // 1.5V
            {
                particleChildren[i].gameObject.SetActive(true);
            }
            else if (voltage == 2) // 3V
            {
                if (i == 10) // 10th child (0-based index)
                {
                    particleChildren[i].gameObject.SetActive(false);
                }
                else
                {
                    particleChildren[i].gameObject.SetActive(true);
                }
            }
            else if (voltage == 3) // 4.5V
            {
                if (i == 9 || i == 10) // 9th and 10th children (0-based index)
                {
                    particleChildren[i].gameObject.SetActive(false);
                }
                else
                {
                    particleChildren[i].gameObject.SetActive(true);
                }
            }
        }

        // Adjust simulation speed for active particles
        foreach (var ps in particles)
        {
            if (ps.gameObject.activeSelf)
            {
                var main = ps.main;
                main.simulationSpeed = speed; // Set specific speed based on voltage
            }
        }
    }
    #endregion

    #region Quiz Handling
    /// <summary>
    /// Displays the quiz after a specified delay.
    /// </summary>
    private IEnumerator ShowQuizAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        List<Question> questionList = selectedMaterial switch
        {
            WireMaterial.Nichrome => Question1OnNichrome,
            WireMaterial.Aluminium => Question1OnAluminium,
            WireMaterial.Copper => Question1OnCopper,
            WireMaterial.Tungsten => Question1OnTungsten,
            _ => new List<Question>()
        };

        DisplayQuestion(questionList);
    }

    /// <summary>
    /// Displays the quiz using the QuizManager component.
    /// </summary>
    private void DisplayQuestion(List<Question> questionList)
    {
        quizPanel.SetActive(true);
        QuizManager quizManager = quizPanel.GetComponent<QuizManager>();
        if (quizManager != null)
        {
            quizManager.Initialize(questionList, OnQuizAnswered);
        }
        else
        {
            Debug.LogError("QuizManager component not found on quizPanel!");
            ResetActivity();
        }
    }

    /// <summary>
    /// Called when the quiz is answered.
    /// </summary>
    private void OnQuizAnswered()
    {
        // Reset the simulation and show itext3 with VO3
        ResetActivity();
        StartActivity();
        instructionParent.SetActive(true);
        instructionText.text = "Select the type of material for the wire.";
        audioManager.Play(2); // Play VO3


      //  selectWireButton.onClick.AddListener(ToggleMaterialPanel);
        nichromeButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Nichrome));
        aluminiumButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Aluminium));
        copperButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Copper));
        tungstenButton.onClick.AddListener(() => SelectMaterial(WireMaterial.Tungsten));

        // Set up slider listeners for real-time updates
        lengthSlider.onValueChanged.AddListener(delegate { OnSliderChanged(); });
        thicknessSlider.onValueChanged.AddListener(delegate { OnSliderChanged(); });
        voltageSlider.onValueChanged.AddListener(delegate { OnSliderChanged(); });
        CameraController_LOR.instance.ResetFocus();
    }
    #endregion
}