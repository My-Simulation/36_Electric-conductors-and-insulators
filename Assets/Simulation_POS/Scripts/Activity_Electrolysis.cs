//using System;
//using System.Collections;
//using System.Collections.Generic; // Added for List<T>
//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;

//public class Activity_Electrolysis : MonoBehaviour, IActivity
//{
//    // Existing serialized fields
//    [SerializeField] private GameObject switchArrow;
//    [SerializeField] private GameObject beakerArrow;
//    [SerializeField] private GameObject rightBeakerArrow;
//    [SerializeField] private GameObject leftBeakerArrow;
//    [SerializeField] private GameObject machisArrow;
//    [SerializeField] private GameObject ball;
//    [SerializeField] private GameObject particle;
//   // [SerializeField] private Animator beakerAnimator;
//    //[SerializeField] private Animator rightTestTubeAnimator;
//    //[SerializeField] private Animator leftTestTubeAnimator;
//   // [SerializeField] private Animator matchstickAnimator;
//    [SerializeField] private Button oxygenButton;
//    [SerializeField] private Button hydrogenButton;
//    [SerializeField] private GameObject instructionTextParent;
//    [SerializeField] private GameObject feedbackTextParentRight;
//    [SerializeField] private GameObject feedbackTextParentWrong;
//    [SerializeField] private GameObject observationTextParent;
 
//    [SerializeField] private TextMeshProUGUI instructionText;
//    [SerializeField] private TextMeshProUGUI feedbackTextRight;
//    [SerializeField] private TextMeshProUGUI feedbackTextWrong;
//    [SerializeField] private TextMeshProUGUI observationText;

//    [SerializeField] private GameObject OnInitialRighttubeObj;
//    [SerializeField] private GameObject OnRightTubeReturnObj;

//    [SerializeField] private GameObject OnInitialLefttubeObj;
//    [SerializeField] private GameObject OnLeftTubeReturnObj;


//    [SerializeField] private GameObject OnInitialMachis;
//    [SerializeField] private GameObject OnMachisCheckTube;
//  //  [SerializeField] private GameObject Target;

//    // **New serialized field for molecule animation GameObjects**
//    [SerializeField] private List<GameObject> moleculeGameObjects; // List of GameObjects with animations
//    public Collider tubcollider;
//    // State tracking
//    private int currentStep = 0;

//    public Vector3 rightbeakerPos;
//    public Vector3 leftbeakerPos;
//    public Quaternion rightbeakerRot;
//    public Quaternion leftbeakerRot;


//    public Vector3 machisPos;
//    public Quaternion machisRot;
//    // Instructional and feedback texts (unchanged)
//    private string itext1 = "Switch on the battery to see the process of electrolysis of water.";
//    private string itext2 = "Click on the beaker to see the reaction.";
//    private string itext3 = "Test the gases formed in the test tubes- click on the tube which has less amount of gas.";
//    private string itext4 = "Bring a burning matchstick near the test tube. Select your answer and submit your observation.";
//    private string itext5 = "Click on the test tube which has more amount of gas.";
//    private string observation = "Electricity decomposes water into hydrogen and oxygen gas. The amount of hydrogen produced is double the amount of oxygen produced during the electrolysis of water.";
//    private string correctOxygen = "Correct. Oxygen supports burning so the matchstick burns brighter.";
//    private string incorrectOxygen = "That’s not correct. Hydrogen does not make the burning matchstick brighter. Do the experiment again for better understanding.";
//    private string correctHydrogen = "Correct. Hydrogen burns with a pop sound when a burning matchstick is brought near it.";
//    private string incorrectHydrogen = "That’s not correct. Oxygen does not produce a pop sound when a burning matchstick is brought near it. Carry out the experiment again for better understanding.";

//    // Start the activity
//    public void StartActivity()
//    {
//        ResetActivity();
//        currentStep = 0;
//        // Show initial arrow and instruction text
//        OnInitialRighttubeObj.SetActive(true);
//        OnInitialLefttubeObj.SetActive(true);
//        OnInitialMachis.SetActive(true);
//        OnMachisCheckTube.SetActive(false);
//        OnLeftTubeReturnObj.SetActive(false);
//        OnRightTubeReturnObj.SetActive(false);
//        switchArrow.SetActive(true);
//        beakerArrow.SetActive(false);
//        rightBeakerArrow.SetActive(false);
//        leftBeakerArrow.SetActive(false);
//        machisArrow.SetActive(false);
//        ball.SetActive(false);
//        particle.SetActive(false);
//        instructionText.text = itext1;
//        feedbackTextRight.text = "";
//        feedbackTextWrong.text = "";
//        observationText.text = observation;
//        SetTextParentActive(instructionTextParent);
//        // Reset animations to idle
//      //  beakerAnimator.Play("Idle");
//        OnInitialRighttubeObj.GetComponent<Animator>().Play("Idle");
//        OnInitialLefttubeObj.GetComponent<Animator>().Play("Idle");
//        OnInitialMachis.GetComponent<Animator>().Play("Idle");
//        OnRightTubeReturnObj.GetComponent<Animator>().Play("Idle");
//        OnLeftTubeReturnObj.GetComponent<Animator>().Play("Idle");
//        OnMachisCheckTube.GetComponent<Animator>().Play("Idle");
//        tubcollider.enabled = false;
        
//        // **Reset molecule animations**
//        foreach (var mol in moleculeGameObjects)
//        {
//            mol.SetActive(false);
//            var animator = mol.GetComponent<Animator>();
//            if (animator != null)
//            {
//                animator.Rebind(); // Reset animator to initial state
//                animator.Play("Idle"); // Set to idle state
//            }
//        }
//        // Hide buttons
//        oxygenButton.gameObject.SetActive(false);
//        hydrogenButton.gameObject.SetActive(false);
//        OnInitialLefttubeObj.transform.localPosition = leftbeakerPos;
//        OnInitialRighttubeObj.transform.localPosition = rightbeakerPos;
//        OnInitialLefttubeObj.transform.localRotation = leftbeakerRot;
//        OnInitialRighttubeObj.transform.localRotation = rightbeakerRot;
//        OnInitialMachis.transform.localRotation = machisRot;
//        OnInitialMachis.transform.localPosition = machisPos;
//    }

//    // Reset the activity to the initial state
//    public void ResetActivity()
//    {
//        tubcollider.enabled = false;
//        StopAllCoroutines(); // Stop any ongoing animations or sequences
//        currentStep = 0;
//        // Reset arrows
//        switchArrow.SetActive(false);
//        beakerArrow.SetActive(false);
//        rightBeakerArrow.SetActive(false);
//        OnInitialRighttubeObj.GetComponent<Animator>().Rebind();
//        OnInitialRighttubeObj.GetComponent<Animator>().Play("Idle");
//        OnInitialLefttubeObj.GetComponent<Animator>().Rebind();
//        OnInitialLefttubeObj.GetComponent<Animator>().Play("Idle");
//        OnInitialMachis.GetComponent<Animator>().Rebind();
//        OnInitialMachis.GetComponent<Animator>().Play("Idle");
//        OnRightTubeReturnObj.GetComponent<Animator>().Rebind();
//        OnRightTubeReturnObj.GetComponent<Animator>().Play("Idle");
//        OnLeftTubeReturnObj.GetComponent<Animator>().Rebind();
//        OnLeftTubeReturnObj.GetComponent<Animator>().Play("Idle");
//        OnMachisCheckTube.GetComponent<Animator>().Rebind();
//        OnMachisCheckTube.GetComponent<Animator>().Play("Idle");
//        leftBeakerArrow.SetActive(false);
//        machisArrow.SetActive(false);
//        OnInitialRighttubeObj.SetActive(true);
//        OnInitialLefttubeObj.SetActive(true);
//        OnLeftTubeReturnObj.SetActive(false);
//        OnRightTubeReturnObj.SetActive(false);
//        OnInitialMachis.SetActive(true);
//        OnMachisCheckTube.SetActive(false);
//        OnInitialLefttubeObj.transform.localPosition = leftbeakerPos;
//        OnInitialRighttubeObj.transform.localPosition = rightbeakerPos;
//        OnInitialLefttubeObj.transform.localRotation = leftbeakerRot;
//        OnInitialRighttubeObj.transform.localRotation = rightbeakerRot;
//        OnInitialMachis.transform.localRotation = machisRot;
//        OnInitialMachis.transform.localPosition = machisPos;
//        // Reset electrolysis objects
//        ball.SetActive(false);
//        particle.SetActive(false);
//        // Reset texts
//        instructionText.text = itext1;
//        feedbackTextRight.text = "";
//        feedbackTextWrong.text = "";
//        observationText.text = observation;
//        SetTextParentActive(null);
//        // Reset animations to idle
//       // beakerAnimator.Play("Idle");
       
        
//        // **Reset molecule animations**
//        foreach (var mol in moleculeGameObjects)
//        {
//            mol.SetActive(false);
//            var animator = mol.GetComponent<Animator>();
//            if (animator != null)
//            {
//                animator.Rebind(); // Reset animator to initial state
//                animator.Play("Idle"); // Set to idle state
//            }
//        }
//        // Hide buttons
//        oxygenButton.gameObject.SetActive(false);
//        hydrogenButton.gameObject.SetActive(false);
//    }

//    // Handle battery switch click (unchanged)
//    public void OnSwitchClicked()
//    {
//        if (currentStep == 0)
//        {
//            currentStep = 1;
//            switchArrow.SetActive(false);
//            ball.SetActive(true);
            
//            SetTextParentActive(null);
//            StartCoroutine(ParticleON());
//        }
//    }
//    IEnumerator ParticleON() {
//        yield return new WaitForSeconds(2);
//        particle.SetActive(true);
//        beakerArrow.SetActive(true);
//        instructionText.text = itext2;
//        SetTextParentActive(instructionTextParent);
//        tubcollider.enabled = true;
//    }
//    // Handle beaker click
//    public void OnBeakerClicked()
//    {
//        tubcollider.enabled = false;
//        if (currentStep == 1)
//        {
//            currentStep = 2;
//            beakerArrow.SetActive(false);
//            SetTextParentActive(null); // Turn off all text during animation
//          //  CameraController_LOR.instance.FocusOnChild(Target.transform);
//            // Start the reaction sequence
//            StartCoroutine(BeakerReactionSequence());
//        }
//        ball.SetActive(false);
//    }

//    // **New coroutine to handle the full reaction sequence**
//    private IEnumerator BeakerReactionSequence()
//    {
//        // Play beaker reaction animation
//        //beakerAnimator.Play("Reaction");
//        //yield return StartCoroutine(WaitForAnimationCoroutine(beakerAnimator, "Reaction"));

//        // Play molecule animations one by one

//        for(int i = 0; i<moleculeGameObjects.Count; i++)
//        {
//            moleculeGameObjects[i].SetActive(true);
//            var animator = moleculeGameObjects[i].GetComponent<Animator>();
//            if (animator != null)
//            {
//                animator.Play("Take 001");
//                // yield return new WaitForSeconds(5f);
//                if(i == 0 || i == 1)
//                {
//                    yield return new WaitForSeconds(4.2f);
//                }else if(i == 3 || i == 4 || i == 5 || i ==6)
//                {
//                    yield return new WaitForSeconds(8.4f);
//                }
//                else {
//                    yield return new WaitForSeconds(6f);
//                }
//            }

//                //    yield return StartCoroutine(WaitForAnimationCoroutine(animator, "Take 001"));
//            moleculeGameObjects[i].SetActive(false);
//            }
        
//        //foreach (var mol in moleculeGameObjects)
//        //{
//        //    mol.SetActive(true);
//        //    var animator = mol.GetComponent<Animator>();
//        //    if (animator != null)
//        //    {
//        //        animator.Play("Take 001");
//        //       // yield return new WaitForSeconds(5f);
//        //       if()
//        //        yield return StartCoroutine(WaitForAnimationCoroutine(animator, "Take 001"));
//        //    }
//        //    mol.SetActive(false);
//        //}

//        // After all animations, proceed to next step
//        rightBeakerArrow.SetActive(true);
//        instructionText.text = itext3;
//        SetTextParentActive(instructionTextParent);
//        particle.SetActive(false);
//    }

//    // Handle right test tube click (unchanged)
//    public void OnRightTestTubeClicked()
//    {
//        if (currentStep == 2)
//        {
//            currentStep = 3;
//            rightBeakerArrow.SetActive(false);
//            SetTextParentActive(null);
//            OnInitialRighttubeObj.GetComponent<Animator>().Play("right");
//            //StartCoroutine(WaitForAnimation(OnInitialRighttubeObj.GetComponent<Animator>(), "right", () =>
//            //{
//            //    //machisArrow.SetActive(true);
//            //    //instructionText.text = itext4;
//            //    //SetTextParentActive(instructionTextParent);
//            //    //OnInitialRighttubeObj.SetActive(false);
//            //    //OnRightTubeReturnObj.SetActive(true);

//            //}));
//            StartCoroutine(onRightClickAfter());
//        }
//    }
//    IEnumerator onRightClickAfter() {

//        yield return new WaitForSeconds(9);
//        machisArrow.SetActive(true);
//        instructionText.text = itext4;
//        SetTextParentActive(instructionTextParent);
//        OnInitialRighttubeObj.SetActive(false);
//        OnRightTubeReturnObj.SetActive(true);

//    }
//    // Handle matchstick click (unchanged)
//    public void OnMatchstickClicked()
//    {
//        if (currentStep == 3)
//        {
//            machisArrow.SetActive(false);
//            SetTextParentActive(null);
//            OnInitialMachis.GetComponent<Animator>().Play("firstClickAnim");
//            //StartCoroutine(WaitForAnimation(OnLeftTubeReturnObj.GetComponent<Animator>(), "firstClickAnim", () =>
//            //{
//            //    oxygenButton.gameObject.SetActive(true);
//            //    hydrogenButton.gameObject.SetActive(true);
//            //    instructionText.text = itext4;
//            //    SetTextParentActive(instructionTextParent);
//            //    OnInitialMachis.SetActive(false);
//            //    OnMachisCheckTube.SetActive(true);
//            //}));
//            StartCoroutine(onMatchStickClickAfter());
//        }
//    }

//    IEnumerator onMatchStickClickAfter()
//    {
//        yield return new WaitForSeconds(12);
       
//        oxygenButton.gameObject.SetActive(true);
//        hydrogenButton.gameObject.SetActive(true);
//        instructionText.text = itext4;
//        SetTextParentActive(instructionTextParent);
//        OnInitialMachis.SetActive(false);
//        OnMachisCheckTube.SetActive(true);
//    }

//    // Handle left test tube click (unchanged)
//    public void OnLeftTestTubeClicked()
//    {
//        if (currentStep == 4)
//        {
//            currentStep = 5;
//            leftBeakerArrow.SetActive(false);
//            SetTextParentActive(null);
//            OnInitialLefttubeObj.GetComponent<Animator>().Play("left");
//            //StartCoroutine(WaitForAnimation(OnInitialLefttubeObj.GetComponent<Animator>(), "left", () =>
//            //{
//            //    //OnMachisCheckTube.GetComponent<Animator>().Play("LeftbekaerInsideAnim");
//            //    StartCoroutine(WaitForAnimation(OnMachisCheckTube.GetComponent<Animator>(), "LeftbekaerInsideAnim", () =>
//            //    {
//            //        oxygenButton.gameObject.SetActive(true);
//            //        hydrogenButton.gameObject.SetActive(true);
//            //        instructionText.text = itext4;
//            //        SetTextParentActive(instructionTextParent);
//            //        OnInitialLefttubeObj.SetActive(false);
//            //        OnLeftTubeReturnObj.SetActive(true);

//            //    }));
//            //}));
//            StartCoroutine(OnLeftTestTubeClickedAfter());
//        }
//    }

//   IEnumerator OnLeftTestTubeClickedAfter()
//    {
//        yield return new WaitForSeconds(9);
//        OnMachisCheckTube.GetComponent<Animator>().Play("LeftbekaerInsideAnim");
//        StartCoroutine(OnLeftTestTubeClickedAfterMachis());
//    }
//    IEnumerator OnLeftTestTubeClickedAfterMachis()
//    {
//        yield return new WaitForSeconds(3);
//        oxygenButton.gameObject.SetActive(true);
//        hydrogenButton.gameObject.SetActive(true);
//        instructionText.text = itext4;
//        SetTextParentActive(instructionTextParent);
//        OnInitialLefttubeObj.SetActive(false);
//        OnLeftTubeReturnObj.SetActive(true);
//    }


//    // Handle oxygen button selection (unchanged)
//    public void OnOxygenSelected()
//    {
//        oxygenButton.gameObject.SetActive(false);
//        hydrogenButton.gameObject.SetActive(false);
//        SetTextParentActive(null);
//        if (currentStep == 3)
//        {
//            feedbackTextRight.text = correctOxygen;
//            SetTextParentActive(feedbackTextParentRight);
//            OnRightTubeReturnObj.GetComponent<Animator>().Play("return");
//            OnMachisCheckTube.GetComponent<Animator>().Play("ReturnAnim");
//            //StartCoroutine(WaitForAnimation(OnMachisCheckTube.GetComponent<Animator>(), "ReturnAnim", () =>
//            //{
//            //    feedbackTextRight.text = "";
//            //    SetTextParentActive(null);
//            //    currentStep = 4;
//            //    leftBeakerArrow.SetActive(true);
//            //    instructionText.text = itext5;
//            //    SetTextParentActive(instructionTextParent);
//            //}));
//            StartCoroutine(onOxygenSelectedAfter());
//        }
//        else if (currentStep == 5)
//        {
//            OnInitialMachis.SetActive(true);
//            OnMachisCheckTube.SetActive(false);
//            feedbackTextWrong.text = incorrectHydrogen;
//            SetTextParentActive(feedbackTextParentWrong);
//            OnLeftTubeReturnObj.GetComponent<Animator>().Play("return");
//            OnInitialMachis.GetComponent<Animator>().Play("finalReturnOriginalAnim");
//            //StartCoroutine(WaitForAnimation(OnInitialMachis.GetComponent<Animator>(), "finalReturnOriginalAnim", () =>
//            //{
//            //    feedbackTextWrong.text = "";
//            //    SetTextParentActive(observationTextParent);
//            //}));
//            StartCoroutine(onOxygenSelectedAfter());
//        }
//    }

//    IEnumerator onOxygenSelectedAfter()
//    {
        
//        if (currentStep == 3)
//        {
//            yield return new WaitForSeconds(10);
//            feedbackTextRight.text = "";
//            SetTextParentActive(null);
//            currentStep = 4;
//            leftBeakerArrow.SetActive(true);
//            instructionText.text = itext5;
//            SetTextParentActive(instructionTextParent);
//        }

//        else if (currentStep == 5)
//        {
//            yield return new WaitForSeconds(9);
//            feedbackTextWrong.text = "";
//            SetTextParentActive(observationTextParent);
//        }
//        }
//    // Handle hydrogen button selection (unchanged)
//    public void OnHydrogenSelected()
//    {
//        oxygenButton.gameObject.SetActive(false);
//        hydrogenButton.gameObject.SetActive(false);
//        SetTextParentActive(null);
//        if (currentStep == 3)
//        {
//            feedbackTextWrong.text = incorrectOxygen;
//            SetTextParentActive(feedbackTextParentWrong);
//            OnRightTubeReturnObj.GetComponent<Animator>().Play("return");
//            OnMachisCheckTube.GetComponent<Animator>().Play("ReturnAnim");
//            //StartCoroutine(WaitForAnimation(OnMachisCheckTube.GetComponent<Animator>(), "ReturnAnim", () =>
//            //{
//            //    feedbackTextWrong.text = "";
//            //    SetTextParentActive(null);
//            //    currentStep = 4;
//            //    leftBeakerArrow.SetActive(true);
//            //    instructionText.text = itext5;
//            //    SetTextParentActive(instructionTextParent);
//            //}));
//            StartCoroutine(onHydrogenSelectedAfter());
//        }
//        else if (currentStep == 5)
//        {
//            OnInitialMachis.SetActive(true);
//            OnMachisCheckTube.SetActive(false);
//            feedbackTextRight.text = correctHydrogen;
//            SetTextParentActive(feedbackTextParentRight);
//            OnLeftTubeReturnObj.GetComponent<Animator>().Play("return");
//            OnInitialMachis.GetComponent<Animator>().Play("finalReturnOriginalAnim");
//            //StartCoroutine(WaitForAnimation(OnInitialMachis.GetComponent<Animator>(), "finalReturnOriginalAnim", () =>
//            //{
//            //    feedbackTextRight.text = "";
//            //    SetTextParentActive(observationTextParent);
//            //}));
//            StartCoroutine(onHydrogenSelectedAfter());
//        }
//    }
//    IEnumerator onHydrogenSelectedAfter()
//    {

//        if (currentStep == 3)
//        {
//            yield return new WaitForSeconds(10);
//            feedbackTextWrong.text = "";
//            SetTextParentActive(null);
//            currentStep = 4;
//            leftBeakerArrow.SetActive(true);
//            instructionText.text = itext5;
//            SetTextParentActive(instructionTextParent);
//        }

//        else if (currentStep == 5)
//        {
//            yield return new WaitForSeconds(9);
//            feedbackTextWrong.text = "";
//            SetTextParentActive(observationTextParent);
//        }
//    }
//    // Helper method to manage text parent visibility (unchanged)
//    private void SetTextParentActive(GameObject activeParent)
//    {
//        instructionTextParent.SetActive(activeParent == instructionTextParent);
//        feedbackTextParentWrong.SetActive(activeParent == feedbackTextParentWrong);
//        feedbackTextParentRight.SetActive(activeParent == feedbackTextParentRight);
//        observationTextParent.SetActive(activeParent == observationTextParent);
//    }

//    // Existing coroutine to wait for an animation with a callback
//    private IEnumerator WaitForAnimation(Animator animator, string animationName, Action onComplete)
//    {
//        while (animator.GetCurrentAnimatorStateInfo(0).IsName(animationName) &&
//               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
//        {
//            yield return null;
//        }
//        onComplete();
//    }

//    // **New coroutine to wait for an animation without a callback**
//    private IEnumerator WaitForAnimationCoroutine(Animator animator, string animationName)
//    {
//        animator.Play(animationName);
//        while (animator.GetCurrentAnimatorStateInfo(0).IsName(animationName) &&
//               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
//        {
//            yield return null;
//        }
//    }
//}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Activity_Electrolysis : MonoBehaviour, IActivity
{
    // Existing serialized fields
    [SerializeField] private GameObject switchArrow;
    [SerializeField] private GameObject beakerArrow;
    [SerializeField] private GameObject rightBeakerArrow;
    [SerializeField] private GameObject leftBeakerArrow;
    [SerializeField] private GameObject machisArrow;
    [SerializeField] private GameObject ball;
    [SerializeField] private GameObject particle;
    [SerializeField] private Button oxygenButton;
    [SerializeField] private Button hydrogenButton;
    [SerializeField] private GameObject instructionTextParent;
    [SerializeField] private GameObject feedbackTextParentRight;
    [SerializeField] private GameObject feedbackTextParentWrong;
    [SerializeField] private GameObject observationTextParent;
    [SerializeField] private TextMeshProUGUI instructionText;
    [SerializeField] private TextMeshProUGUI feedbackTextRight;
    [SerializeField] private TextMeshProUGUI feedbackTextWrong;
    [SerializeField] private TextMeshProUGUI observationText;

    [SerializeField] private GameObject OnInitialRighttubeObj;
    [SerializeField] private GameObject OnRightTubeReturnObj;
    [SerializeField] private GameObject OnInitialLefttubeObj;
    [SerializeField] private GameObject OnLeftTubeReturnObj;
    [SerializeField] private GameObject OnInitialMachis;
    [SerializeField] private GameObject OnMachisCheckTube;

    [SerializeField] private List<GameObject> moleculeGameObjects;

    public GameObject particleForRight;
    public GameObject particleForLeft;


    public GameObject particleForRightInitial;
    public GameObject particleForLeftInitial;
    public GameObject particleForMachis;
    public Collider tubcollider;

    public GameObject tipHolder;

    public GameObject LightPower;

    // State tracking
    private int currentStep = 0;

    // Public variables for initial positions and rotations
    public Vector3 rightbeakerPos;
    public Vector3 leftbeakerPos;
    public Quaternion rightbeakerRot;
    public Quaternion leftbeakerRot;
    public Vector3 machisPos;
    public Quaternion machisRot;
    [SerializeField] private GameObject Target;
    // Instructional and feedback texts
    private string itext1 = "Switch on the battery to see the process of electrolysis of water.";
    private string itext2 = "Click on the beaker to see the reaction.";
    private string itext3 = "Test the gases formed in the test tubes- click on the tube which has less amount of gas.";
    private string itext4 = "Bring a burning matchstick near the test tube. Select your answer and submit your observation.";
    private string itext5 = "Click on the test tube which has more amount of gas.";
    private string observation = "Electricity decomposes water into hydrogen and oxygen gas. The amount of hydrogen produced is double the amount of oxygen produced during the electrolysis of water.";
    private string correctOxygen = "Correct. Oxygen supports burning so the matchstick burns brighter.";
    private string incorrectOxygen = "That’s not correct. Hydrogen does not make the burning matchstick brighter. Do the experiment again for better understanding.";
    private string correctHydrogen = "Correct. Hydrogen burns with a pop sound when a burning matchstick is brought near it.";
    private string incorrectHydrogen = "That’s not correct. Oxygen does not produce a pop sound when a burning matchstick is brought near it. Carry out the experiment again for better understanding.";

    // Awake to initialize starting positions and rotations
    private void Awake()
    {
        // Store initial positions and rotations if not set in Inspector
        if (rightbeakerPos == Vector3.zero) rightbeakerPos = OnInitialRighttubeObj.transform.localPosition;
        if (leftbeakerPos == Vector3.zero) leftbeakerPos = OnInitialLefttubeObj.transform.localPosition;
        if (machisPos == Vector3.zero) machisPos = OnInitialMachis.transform.localPosition;
        if (rightbeakerRot == Quaternion.identity) rightbeakerRot = OnInitialRighttubeObj.transform.localRotation;
        if (leftbeakerRot == Quaternion.identity) leftbeakerRot = OnInitialLefttubeObj.transform.localRotation;
        if (machisRot == Quaternion.identity) machisRot = OnInitialMachis.transform.localRotation;
    }

    // Start the activity
    public void StartActivity()
    {
        ResetActivity(); // Call reset to ensure clean state
        currentStep = 0;
        switchArrow.SetActive(true);
        instructionText.text = itext1;
        SetTextParentActive(instructionTextParent);
        tipHolder.SetActive(true);
    }

    // Reset the activity to the initial state
    public void ResetActivity()
    {
        tubcollider.enabled = false;
        StopAllCoroutines(); // Stop any ongoing animations or sequences
        currentStep = 0;
        tipHolder.SetActive(false);
        // Reset arrows
        switchArrow.SetActive(false);
        beakerArrow.SetActive(false);
        rightBeakerArrow.SetActive(false);
        leftBeakerArrow.SetActive(false);
        machisArrow.SetActive(false);

        // Reset GameObjects visibility
        OnInitialRighttubeObj.SetActive(true);
        OnInitialLefttubeObj.SetActive(true);
        OnLeftTubeReturnObj.SetActive(false);
        OnRightTubeReturnObj.SetActive(false);
        OnInitialMachis.SetActive(true);
        OnMachisCheckTube.SetActive(false);
        LightPower.SetActive(false);
        // Reset transforms BEFORE animations to ensure they take effect
        OnInitialRighttubeObj.transform.localPosition = rightbeakerPos;
        OnInitialRighttubeObj.transform.localRotation = rightbeakerRot;
        OnInitialLefttubeObj.transform.localPosition = leftbeakerPos;
        OnInitialLefttubeObj.transform.localRotation = leftbeakerRot;
        OnInitialMachis.transform.localPosition = machisPos;
        OnInitialMachis.transform.localRotation = machisRot;

        // Reset animations
        Animator rightTubeAnimator = OnInitialRighttubeObj.GetComponent<Animator>();
        Animator leftTubeAnimator = OnInitialLefttubeObj.GetComponent<Animator>();
        Animator machisAnimator = OnInitialMachis.GetComponent<Animator>();
        Animator rightReturnAnimator = OnRightTubeReturnObj.GetComponent<Animator>();
        Animator leftReturnAnimator = OnLeftTubeReturnObj.GetComponent<Animator>();
        Animator machisCheckAnimator = OnMachisCheckTube.GetComponent<Animator>();

        if (rightTubeAnimator != null)
        {
           // rightTubeAnimator.Rebind();
            rightTubeAnimator.Play("Idle");
        }
        if (leftTubeAnimator != null)
        {
          //  leftTubeAnimator.Rebind();
            leftTubeAnimator.Play("Idle");
        }
        if (machisAnimator != null)
        {
           // machisAnimator.Rebind();
            machisAnimator.Play("Idle");
        }
        if (rightReturnAnimator != null)
        {
           // rightReturnAnimator.Rebind();
            rightReturnAnimator.Play("Idle");
        }
        if (leftReturnAnimator != null)
        {
            //leftReturnAnimator.Rebind();
            leftReturnAnimator.Play("Idle");
        }
        if (machisCheckAnimator != null)
        {
           // machisCheckAnimator.Rebind();
            machisCheckAnimator.Play("Idle");
        }

        // Reset electrolysis objects
        ball.SetActive(false);
        particle.SetActive(false);

        // Reset texts
        instructionText.text = itext1;
        feedbackTextRight.text = "";
        feedbackTextWrong.text = "";
        observationText.text = observation;
        SetTextParentActive(null);

        particleForMachis.SetActive(false);
        particleForLeft.SetActive(false);
        particleForRight.SetActive(false);

        particleForLeftInitial.SetActive(false);
        particleForRightInitial.SetActive(false);
        // Reset molecule animations
        foreach (var mol in moleculeGameObjects)
        {
            mol.SetActive(false);
            var animator = mol.GetComponent<Animator>();
            if (animator != null)
            {
                animator.Rebind();
                animator.Play("Idle");
            }
        }

        // Hide buttons
        oxygenButton.gameObject.SetActive(false);
        hydrogenButton.gameObject.SetActive(false);
        CameraController_LOR.instance.ResetFocus();
    }

    // Handle battery switch click
    public void OnSwitchClicked()
    {
        if (currentStep == 0)
        {
            currentStep = 1;
            switchArrow.SetActive(false);
            ball.SetActive(true);
            SetTextParentActive(null);
            StartCoroutine(ParticleON());
            LightPower.SetActive(true);
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();
        }
    }

    IEnumerator ParticleON()
    {
        yield return new WaitForSeconds(2);
        particle.SetActive(true);
        beakerArrow.SetActive(true);
        instructionText.text = itext2;
        SetTextParentActive(instructionTextParent);
        tubcollider.enabled = true;
        AudioManager.instance.Play(7);
    }

    // Handle beaker click
    public void OnBeakerClicked()
    {
        
        if (currentStep == 1)
        {
            CameraController_LOR.instance.FocusOnChild(Target.transform);
            tubcollider.enabled = false;
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();
            currentStep = 2;
            beakerArrow.SetActive(false);
            SetTextParentActive(null);
           // ball.SetActive(false);
            StartCoroutine(BeakerReactionSequence());
        }
    }

    // Coroutine to handle the full reaction sequence
    private IEnumerator BeakerReactionSequence()
    {
        particleForLeftInitial.SetActive(true);
        particleForRightInitial.SetActive(true);
        for (int i = 0; i < moleculeGameObjects.Count; i++)
        {
            moleculeGameObjects[i].SetActive(true);
            var animator = moleculeGameObjects[i].GetComponent<Animator>();
            if (animator != null)
            {
                animator.Play("Take 001");
                if (i == 0 || i == 1)
                {
                    yield return new WaitForSeconds(4.2f);
                }
                else if (i == 3 || i == 4 || i == 5 || i == 6)
                {
                    yield return new WaitForSeconds(8.4f);
                }
                else
                {
                    yield return new WaitForSeconds(6f);
                }
            }
            moleculeGameObjects[i].SetActive(false);
        }

        rightBeakerArrow.SetActive(true);
        instructionText.text = itext3;
        SetTextParentActive(instructionTextParent);
        AudioManager.instance.Play(8);
        particle.SetActive(false);
        CameraController_LOR.instance.ResetFocus();
    }

    // Handle right test tube click
    public void OnRightTestTubeClicked()
    {
        if (currentStep == 2)
        {
            currentStep = 3;
            rightBeakerArrow.SetActive(false);
            SetTextParentActive(null);
            OnInitialRighttubeObj.GetComponent<Animator>().Play("right");
            StartCoroutine(onRightClickAfter());
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();
        }

    }

    IEnumerator onRightClickAfter()
    {
        yield return new WaitForSeconds(9);
        machisArrow.SetActive(true);
        instructionText.text = itext4;
        SetTextParentActive(instructionTextParent);
        AudioManager.instance.Play(9);
        OnInitialRighttubeObj.SetActive(false);
        OnRightTubeReturnObj.SetActive(true);
    }

    // Handle matchstick click
    public void OnMatchstickClicked()
    {
        if (currentStep == 3)
        {
            machisArrow.SetActive(false);
            SetTextParentActive(null);
            OnInitialMachis.GetComponent<Animator>().Play("firstClickAnim");
            particleForMachis.SetActive(true);
            StartCoroutine(onMatchStickClickAfter());
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();

        }
    }

    IEnumerator onMatchStickClickAfter()
    {
        yield return new WaitForSeconds(8);
        particleForRight.SetActive(true);
        yield return new WaitForSeconds(4);
        particleForRight.SetActive(false);
        oxygenButton.gameObject.SetActive(true);
        hydrogenButton.gameObject.SetActive(true);
        instructionText.text = itext4;
        SetTextParentActive(null);
        OnInitialMachis.SetActive(false);
        OnMachisCheckTube.SetActive(true);
    }

    // Handle left test tube click
    public void OnLeftTestTubeClicked()
    {
        if (currentStep == 4)
        {
            currentStep = 5;
            leftBeakerArrow.SetActive(false);
            SetTextParentActive(null);
            OnInitialLefttubeObj.GetComponent<Animator>().Play("left");
            StartCoroutine(OnLeftTestTubeClickedAfter());
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();
        }
    }

    IEnumerator OnLeftTestTubeClickedAfter()
    {
        yield return new WaitForSeconds(9);
        OnMachisCheckTube.GetComponent<Animator>().Play("LeftbekaerInsideAnim");
        StartCoroutine(OnLeftTestTubeClickedAfterMachis());
    }

    IEnumerator OnLeftTestTubeClickedAfterMachis()
    {
       
        OnInitialLefttubeObj.SetActive(false);
        OnLeftTubeReturnObj.SetActive(true);
        yield return new WaitForSeconds(1);
        particleForLeft.SetActive(true);
        yield return new WaitForSeconds(1);
        AudioManager.instance.Play(12);
        yield return new WaitForSeconds(1);
        
        particleForLeft.SetActive(false);
        oxygenButton.gameObject.SetActive(true);
        hydrogenButton.gameObject.SetActive(true);
        instructionText.text = itext4;
        SetTextParentActive(null);
        
        float len = AudioManager.instance.sounds[AudioManager.instance.lastPlayedAudio].clip.length;
        StartCoroutine(WaitAndRun(() => AudioManager.instance.StopAudioToBePlayedFromLanguageChange(), len));
        StartCoroutine(WaitAndRun(() => AudioManager.instance.StopAudioToBePlayedFromLanguageChange1(), len));

    }
    IEnumerator WaitAndRun(Action action, float _t)
    {
        yield return new WaitForSecondsRealtime(_t);
        action();
    }
    // Handle oxygen button selection
    public void OnOxygenSelected()
    {
        oxygenButton.gameObject.SetActive(false);
        hydrogenButton.gameObject.SetActive(false);
        SetTextParentActive(null);
        if (currentStep == 3)
        {
            feedbackTextRight.text = correctOxygen;
            SetTextParentActive(feedbackTextParentRight);
            OnRightTubeReturnObj.GetComponent<Animator>().Play("return");
            OnMachisCheckTube.GetComponent<Animator>().Play("ReturnAnim");
            StartCoroutine(onOxygenSelectedAfter());
        }
        else if (currentStep == 5)
        {
            OnInitialMachis.SetActive(true);
            OnMachisCheckTube.SetActive(false);
            feedbackTextWrong.text = incorrectHydrogen;
            SetTextParentActive(feedbackTextParentWrong);
            OnLeftTubeReturnObj.GetComponent<Animator>().Play("return");
            OnInitialMachis.GetComponent<Animator>().Play("finalReturnOriginalAnim");
            StartCoroutine(onOxygenSelectedAfter());
        }
    }

    IEnumerator onOxygenSelectedAfter()
    {
        if (currentStep == 3)
        {
            yield return new WaitForSeconds(10);
            feedbackTextRight.text = "";
            SetTextParentActive(null);
            currentStep = 4;
            leftBeakerArrow.SetActive(true);
            instructionText.text = itext5;
            AudioManager.instance.Play(10);
            SetTextParentActive(instructionTextParent);
        }
        else if (currentStep == 5)
        {
            yield return new WaitForSeconds(9);
            feedbackTextWrong.text = "";
            particleForMachis.SetActive(false);
            SetTextParentActive(observationTextParent);
        }
    }

    // Handle hydrogen button selection
    public void OnHydrogenSelected()
    {
        oxygenButton.gameObject.SetActive(false);
        hydrogenButton.gameObject.SetActive(false);
        SetTextParentActive(null);
        if (currentStep == 3)
        {
            feedbackTextWrong.text = incorrectOxygen;
            SetTextParentActive(feedbackTextParentWrong);
            OnRightTubeReturnObj.GetComponent<Animator>().Play("return");
            OnMachisCheckTube.GetComponent<Animator>().Play("ReturnAnim");
            StartCoroutine(onHydrogenSelectedAfter());
        }
        else if (currentStep == 5)
        {
            OnInitialMachis.SetActive(true);
            OnMachisCheckTube.SetActive(false);
            feedbackTextRight.text = correctHydrogen;
            SetTextParentActive(feedbackTextParentRight);
            OnLeftTubeReturnObj.GetComponent<Animator>().Play("return");
            OnInitialMachis.GetComponent<Animator>().Play("finalReturnOriginalAnim");
            particleForMachis.SetActive(false);
            StartCoroutine(onHydrogenSelectedAfter());
        }
    }

    IEnumerator onHydrogenSelectedAfter()
    {
        if (currentStep == 3)
        {
            yield return new WaitForSeconds(10);
            feedbackTextWrong.text = "";
            SetTextParentActive(null);
            currentStep = 4;
            leftBeakerArrow.SetActive(true);
            instructionText.text = itext5;
            AudioManager.instance.Play(10);
            SetTextParentActive(instructionTextParent);
        }
        else if (currentStep == 5)
        {
            yield return new WaitForSeconds(9);
            feedbackTextRight.text = ""; // Fixed to clear right feedback
            SetTextParentActive(observationTextParent);
        }
    }

    // Helper method to manage text parent visibility
    private void SetTextParentActive(GameObject activeParent)
    {
        instructionTextParent.SetActive(activeParent == instructionTextParent);
        feedbackTextParentWrong.SetActive(activeParent == feedbackTextParentWrong);
        feedbackTextParentRight.SetActive(activeParent == feedbackTextParentRight);
        observationTextParent.SetActive(activeParent == observationTextParent);
    }

    // Coroutine to wait for an animation with a callback
    private IEnumerator WaitForAnimation(Animator animator, string animationName, Action onComplete)
    {
        while (animator.GetCurrentAnimatorStateInfo(0).IsName(animationName) &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            yield return null;
        }
        onComplete();
    }

    // Coroutine to wait for an animation without a callback
    private IEnumerator WaitForAnimationCoroutine(Animator animator, string animationName)
    {
        animator.Play(animationName);
        while (animator.GetCurrentAnimatorStateInfo(0).IsName(animationName) &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            yield return null;
        }
    }
}