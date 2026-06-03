using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager;
using TMPro;
using System.Collections;

public class Activity_Tyndall : MonoBehaviour, IActivity
{
    // Question lists for each experiment stage
    public List<Question> Question1OnActivity1Finish;
    public List<Question> Question2OnActivity1Finish;
    public List<Question> Question1OnActivity2Finish;
    public List<Question> Question2OnActivity2Finish;
    public List<Question> Question1OnActivity3Finish;
    public List<Question> Question2OnActivity3Finish;

    // UI elements
    public GameObject QuizPanel;
    public TMP_Text instructionText;
    public GameObject instructionText1;
    public GameObject torchTextParent;
    public GameObject observationText1; // Soil observation
    public GameObject observationText2; // Milk observation
    public GameObject observationText3; // Sugar observation

    // Arrow GameObjects for interactions
    public GameObject sugarArrow;
    public GameObject dropperArrow;
    public GameObject soilArrow;
    public GameObject torchArrow;

    // Animators for animations
    public Animator sugarAnimator;
    public Animator dropperAnimator;
    public Animator soilAnimator;
    public Animator torchAnimator;

    public Renderer beakerRenderer; // Assign in Inspector
    public Color initialColor;
    public Color dropColor; // Assign in Inspector (e.g., milk color)
    public Color soilColor; // Assign in Inspector (e.g., soil color)

    private enum ExperimentStep
    {
        AddSugar,
        TorchSugar,
        AddMilk,
        TorchMilk,
        AddSoil,
        TorchSoil,
        Finished
    }

    private void Awake()
    {
        // Capture the initial color of the beaker
        if (beakerRenderer != null)
        {
            initialColor = beakerRenderer.material.color;
        }
        else
        {
            Debug.LogError("Beaker Renderer is not assigned!");
        }
    }

    private ExperimentStep currentStep;

    public void StartActivity()
    {
        SetupInitialState();
    }

    public void ResetActivity()
    {
        SetupResetState();
    }

    private void SetupInitialState()
    {
        currentStep = ExperimentStep.AddSugar;
        QuizPanel.SetActive(false);
        if(FindObjectOfType<ParticleInBottom>() != null)
        {
            FindObjectOfType<ParticleInBottom>().ParticleBottom.SetActive(false);
        }
        sugarAnimator.Play("Idle");
        dropperAnimator.Play("Idle");
        soilAnimator.Play("Idle");
        torchAnimator.Play("Idle");
        torchTextParent.SetActive(false);
        instructionText1.SetActive(true);
        instructionText.text = "Click on the sugar to add it to the beaker.";
        observationText1.SetActive(false);
        observationText2.SetActive(false);
        observationText3.SetActive(false);

        sugarArrow.SetActive(true);
        dropperArrow.SetActive(false);
        soilArrow.SetActive(false);
        torchArrow.SetActive(false);
        DropEffect[] drop = FindObjectsOfType<DropEffect>();
        foreach (var d in drop)
        {
            d.drop1.SetActive(false);
        }
        if (beakerRenderer != null)
        {
            beakerRenderer.material.color = initialColor;
        }
    }

    private void SetupResetState()
    {
        currentStep = ExperimentStep.AddSugar;
        QuizPanel.SetActive(false);
        if (FindObjectOfType<ParticleInBottom>() != null)
        {
            FindObjectOfType<ParticleInBottom>().ParticleBottom.SetActive(false);
        }
        sugarAnimator.Play("Idle");
        dropperAnimator.Play("Idle");
        soilAnimator.Play("Idle");
        torchAnimator.Play("Idle");
        torchTextParent.SetActive(false);
        instructionText1.SetActive(false); // Start with instruction off until clicked
        instructionText.text = "Click on the sugar to add it to the beaker.";
        observationText1.SetActive(false);
        observationText2.SetActive(false);
        observationText3.SetActive(false);

        sugarArrow.SetActive(false);
        dropperArrow.SetActive(false);
        soilArrow.SetActive(false);
        torchArrow.SetActive(false);
        DropEffect[] drop = FindObjectsOfType<DropEffect>();
        foreach(var d in drop)
        {
            d.drop1.SetActive(false);
        }
        if (beakerRenderer != null)
        {
            beakerRenderer.material.color = initialColor;
        }
    }

    // Click Handlers (Called via OnModelClick)
    public void OnSugarClicked()
    {
        if (currentStep == ExperimentStep.AddSugar)
        {
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();
            instructionText1.SetActive(false); // Activate instruction text
            instructionText.text = "Click the torch.";
            sugarAnimator.Play("AddSugar");
        }
    }

    public void OnDropperClicked()
    {
        if (currentStep == ExperimentStep.AddMilk)
        {
            instructionText1.SetActive(false); // Activate instruction text
            instructionText.text = "Click the torch.";
            dropperAnimator.Play("AddMilk");
            StartCoroutine(ChangeBeakerColorSmoothly(dropColor, 11f, 0.1f));
        }
    }

    public void OnSoilClicked()
    {
        if (currentStep == ExperimentStep.AddSoil)
        {
            instructionText1.SetActive(false); // Activate instruction text
            instructionText.text = "Click the torch.";
            soilAnimator.Play("AddSoil");
            StartCoroutine(ChangeBeakerColorSmoothly(soilColor, 4f, 2f));
        }
    }

    public void OnTorchClicked()
    {

        torchTextParent.SetActive(false);
        if (currentStep == ExperimentStep.TorchSugar)
        {
            instructionText1.SetActive(true); // Ensure text is on
            instructionText.text = "The light passing through the sugar solution is not visible.";
            torchAnimator.Play("TorchSugar");
        }
        else if (currentStep == ExperimentStep.TorchMilk)
        {
            instructionText1.SetActive(true); // Ensure text is on
            instructionText.text = "The light passing through the milk solution is visible.";
            torchAnimator.Play("TorchMilk");
        }
        else if (currentStep == ExperimentStep.TorchSoil)
        {
            instructionText1.SetActive(true); // Ensure text is on
            instructionText.text = "The light passing through the soil solution is visible.";
            torchAnimator.Play("TorchSoil");
        }
    }

    // Animation Finish Handlers (Called via Animation Events)
    public void OnSugarAnimationFinish()
    {
        currentStep = ExperimentStep.TorchSugar;
        torchArrow.SetActive(true);
        torchTextParent.SetActive(true);
    }

    public void OnMilkAnimationFinish()
    {
        currentStep = ExperimentStep.TorchMilk;
        torchArrow.SetActive(true);
        torchTextParent.SetActive(true);
    }

    public void OnSoilAnimationFinish()
    {
        currentStep = ExperimentStep.TorchSoil;
        torchArrow.SetActive(true);
        torchTextParent.SetActive(true);
    }

    public void OnTorchSugarAnimationFinish()
    {
        instructionText1.SetActive(false);
        torchTextParent.SetActive(false);
        //observationText3.SetActive(true);
        DisplayQuestion(Question1OnActivity1Finish, OnQuiz_1_Part1_Finish);
    }

    public void OnTorchMilkAnimationFinish()
    {
        instructionText1.SetActive(false);
        torchTextParent.SetActive(false);
       // observationText2.SetActive(true);
        DisplayQuestion(Question1OnActivity2Finish, OnQuiz_2_Part1_Finish);
    }

    public void OnTorchSoilAnimationFinish()
    {
        instructionText1.SetActive(false);
       // observationText1.SetActive(true);
        torchTextParent.SetActive(false);
        DisplayQuestion(Question1OnActivity3Finish, OnQuiz_3_Part1_Finish);
    }

    // Quiz Finish Handlers
    private void OnQuiz_1_Part1_Finish()
    {
        QuizPanel.SetActive(false);
        DisplayQuestion(Question2OnActivity1Finish, OnQuiz_1_Part2_Finish);
    }

    
    public void OnQuiz_1_Part2_Finish()
    {
        QuizPanel.SetActive(false);
        observationText3.SetActive(true);
    }
    public void OnObservation_1_Finish()
    {
        QuizPanel.SetActive(false);
        torchAnimator.Play("Idle"); // Reset torch to idle after quiz
        currentStep = ExperimentStep.AddMilk;
        dropperArrow.SetActive(true);
        instructionText1.SetActive(true);
        instructionText.text = "Click on the dropper.";
        observationText3.SetActive(false);

    }

    public void OnQuiz_2_Part1_Finish()
    {
        QuizPanel.SetActive(false);
        DisplayQuestion(Question2OnActivity2Finish, OnQuiz_2_Part2_Finish);
    }
    public void OnQuiz_2_Part2_Finish()
    {
        observationText2.SetActive(true);
        QuizPanel.SetActive(false);
    }
    public void OnObservation_2_Finish()
{
        QuizPanel.SetActive(false);
        torchAnimator.Play("Idle"); // Reset torch to idle after quiz
        currentStep = ExperimentStep.AddSoil;
        soilArrow.SetActive(true);
        instructionText.text = "Click on the soil.";
        instructionText1.SetActive(true);
        observationText2.SetActive(false);
        if (beakerRenderer != null)
        {
            beakerRenderer.material.color = initialColor;
        }
    }

    private void OnQuiz_3_Part1_Finish()
    {
        QuizPanel.SetActive(false);
        DisplayQuestion(Question2OnActivity3Finish, OnQuiz_3_Part2_Finish);
    }

    public void OnQuiz_3_Part2_Finish()
    {
        QuizPanel.SetActive(false);
        observationText1.SetActive(true);
    }

    public void OnObservation_3_Finish()
    {
        QuizPanel.SetActive(false);
        torchAnimator.Play("Idle"); // Reset torch to idle after quiz
        currentStep = ExperimentStep.Finished;
        instructionText1.SetActive(false);
        instructionText.text = "Experiment completed!";
        observationText1.SetActive(false);
        if (beakerRenderer != null)
        {
            beakerRenderer.material.color = initialColor;
        }
    }

    // Utility Methods
    private void DisplayQuestion(List<Question> questionList, Action onFinish)
    {
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(questionList, onFinish);
    }

    private IEnumerator ChangeBeakerColorSmoothly(Color targetColor, float startDelay, float duration)
    {
        // Wait for 4 seconds after animation starts
        yield return new WaitForSeconds(startDelay);

        // Start the smooth transition
        Color startColor = beakerRenderer.material.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration; // Progress from 0 to 1
            beakerRenderer.material.color = Color.Lerp(startColor, targetColor, t);
            yield return null; // Wait for the next frame
        }

        // Ensure the final color is set exactly
        beakerRenderer.material.color = targetColor;
    }

    private void OnEnable()
    {
        if (currentStep != ExperimentStep.Finished)
        {
            SetupInitialState();
        }
    }
    private void OnDestroy()
    {
        // Reset beaker color to initial when destroyed
        if (beakerRenderer != null)
        {
            beakerRenderer.material.color = initialColor;
        }
    }
}