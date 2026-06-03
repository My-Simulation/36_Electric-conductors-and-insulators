using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Focus_POS : MonoBehaviour
{
    public Transform targetTransform;
    private CameraController_LOR cameraController;
    public Transform targetModel;
    public Transform centerOfModel;
    [HideInInspector] public Transform transformLabel;
    private LineRenderer lineRenderer;
    bool isFocused;
    //public GameObject knobPrefab; // Assign a UI Image prefab in inspector
    private GameObject knobInstance; // Instance of the knob
    private bool hasRenderedLine = false; // Track if we've rendered once
    public bool Wooden;
    public bool Fork;
    public bool notHideLine;

    [Header("Label config and Target")]
    public YatOrbitAngleConfig labelConfig;
    public bool isFocus;
    private static GameObject currentlyFocusedButton = null;

    private void Start()
    {
        cameraController = FindAnyObjectByType<CameraController_LOR>();
        transformLabel = transform.GetChild(0).transform;
        // Get or add LineRenderer component
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        // Basic LineRenderer setup
        lineRenderer.startWidth = 0.0025f;
        lineRenderer.endWidth = 0.014f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.endColor = new Color(0.55f, 0.55f, 0.55f, 1f);
        lineRenderer.startColor = new Color(0.55f, 0.55f, 0.55f, 1f);
        lineRenderer.positionCount = 2;
        if (!notHideLine)
        {
            lineRenderer.enabled = false;
        }
        else
        {
            lineRenderer.enabled = true;
        }

        if (knobPrefab != null)
        {
            knobPrefab.material = firstMat;
        }
        else
        {
            Debug.LogWarning($"knobPrefab is not assigned on {gameObject.name}.", this);
        }
    }


    public bool bulb;
    public bool testProbe;
    public bool swtich;
    public bool cell;
    public void OnClickFocusButton()
    {

        //isFocus = !isFocus;
        //TipsManager.instance.ResetAllLabels();

        //if (isFocus)
        //{
        //   // if (cameraController.focusedObject != centerOfModel)
            
        //        GetComponent<SetInfo>().SetInfoOnScreen();
        //        //if(Wooden)
        //        //{
        //        //    AudioManager.instance.Play(10);
        //        //}
        //        //if(Fork)
        //        //{
        //        //    AudioManager.instance.Play(11);
        //        //}
        //        TipsManager.instance.SetThisActive(transformLabel.GetComponent<Image>());
        //        //Means we are going to focus on this first time
        //        lineRenderer.startColor = new Color(0, 1, 1, 0.01f);
        //        lineRenderer.endColor = new Color(0, 1, 1, 1f);
        //        transform.GetChild(1).GetChild(0).GetComponent<Image>().color = lineRenderer.startColor = new Color(0, 1, 1, 1);
        //    Ykt_CameraMovement.Instance.SetNewAngleAndTarget(labelConfig, targetModel);
        //}
        //    else
        //    {
        //        if (GameManager_Microorganisms.instance != null)
        //        {
        //            GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
        //        }
        //        else
        //        {
        //            GameManager.instance.ClearAllPreviousLabelInfos();
        //        }
        //    Ykt_CameraMovement.Instance.ResetToDefault();
        //}
        // cameraController.FocusOnChild(centerOfModel);
        if (isFocus)
        {
            isFocus = false;
            TipsManager.instance.ResetAllLabels();
            Ykt_CameraMovement.Instance.ResetToDefault();
            currentlyFocusedButton = null;
            if (knobPrefab != null)
            {
                knobPrefab.material = firstMat;
            }
            GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();

            AudioManager.instance.Play(6);
            FindObjectOfType<Menu_POS>().OnClick_HeadPanel("Click on any label to zoom in and read about the particular component.");
        }
        else
        {
            // Unfocus the previously focused button, if any
            if (currentlyFocusedButton != null && currentlyFocusedButton != gameObject)
            {
                var previousButton = currentlyFocusedButton.GetComponent<Focus_POS>();
                if (previousButton != null)
                {
                    previousButton.isFocus = false;
                    // Optionally: Call any unfocus logic directly, e.g., reset colors
                }
            }
            if (bulb)
            {
                AudioManager.instance.Play(11);
            }
            else if (swtich)
            {
                AudioManager.instance.Play(12);
            }
            else if (cell) {
                AudioManager.instance.Play(13);
            }
            else if (testProbe)
            {
                AudioManager.instance.Play(14);
            }
            GetComponent<SetInfo>().SetInfoOnScreen();
            // Focus this button
            isFocus = true;

           
            currentlyFocusedButton = gameObject;
            TipsManager.instance.ResetAllLabels();
            TipsManager.instance.SetThisActive(transformLabel.GetComponent<Image>());
            lineRenderer.startColor = new Color(0, 1, 1, 0.01f);
            lineRenderer.endColor = new Color(0, 1, 1, 1f);
//            transform.GetChild(1).GetChild(0).GetComponent<Image>().color = new Color(0, 1, 1, 1);
            Ykt_CameraMovement.Instance.SetNewAngleAndTarget(labelConfig, targetModel);
            if (knobPrefab != null)
            {
                knobPrefab.material = secondMat;
            }
            FindObjectOfType<Menu_POS>().headPanel.SetActive(false);
        }
    }

    public Material firstMat;
    public Material secondMat;
    public Renderer knobPrefab;
    public Transform lineStart;
    private void Update()
    {
        if (targetModel != null && lineRenderer != null)
        {
            // Calculate middle point with a bend
            Vector3 offset = Vector3.up * 0.17f;
            if (GameManager_Microorganisms.instance)
            {
                offset = Vector3.up * 0.1f;
            }
            Vector3 startPos = lineStart.position;
            Vector3 endPos = targetModel.position;
            Vector3 midPoint = (startPos + endPos) / 3f; // Middle point between start and end

            // Add offset to create bend (adjust as needed)
            Vector3 bendOffset = Vector3.left * 1f; // Bend upward by 1 unit
                                                    // You could also use Vector3.Cross for a perpendicular bend:
                                                    // Vector3 direction = (endPos - startPos).normalized;
                                                    // Vector3 bendOffset = Vector3.Cross(direction, Vector3.up) * 1f;

            midPoint += bendOffset;

            // Update line positions
            lineRenderer.SetPosition(0, startPos);
            //lineRenderer.SetPosition(1, midPoint);
            lineRenderer.SetPosition(1, endPos);

            // Instantiate knob on first render and position it
            if (!hasRenderedLine && knobPrefab != null && knobInstance == null)
            {
               // knobInstance = Instantiate(knobPrefab, transform);
                hasRenderedLine = true;
            }

            // Update knob position if it exists
            if (knobInstance != null)
            {
               // knobInstance.transform.position = endPos;
               // knobInstance.SetActive(true);
            }
        }
        else if (knobInstance != null)
        {
            //knobInstance.SetActive(false); // Hide knob when line isn't rendered
        }
    }

    private void OnDestroy()
    {
        if (knobInstance != null)
        {
           // Destroy(knobInstance); // Clean up when object is destroyed
        }
    }
}
