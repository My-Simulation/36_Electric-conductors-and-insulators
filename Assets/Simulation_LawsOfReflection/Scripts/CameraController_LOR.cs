using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController_LOR : MonoBehaviour
{
    #region Singleton
    [Header("Singleton")]
    [Tooltip("Static reference to the single instance of this script for global access.")]
    public static CameraController_LOR instance;

    private void Awake()
    {
        instance = this;
    }
    #endregion

    #region Camera Targets
    [Header("Camera Targets")]
    [Tooltip("The parent object the camera orbits around when not focused on a child.")]
    public Transform model;

    [Tooltip("The current child object the camera is focusing on (nullable).")]
    public Transform focusedObject;
    #endregion

    #region Rotation Settings
    [Header("Rotation Settings")]
    [Tooltip("Speed of camera rotation based on mouse input.")]
    public float rotationSpeed = 10f;
    #endregion

    #region Zoom Settings
    [Header("Zoom Settings")]
    [Tooltip("Speed of camera zoom based on scroll wheel input.")]
    public float zoomSpeed = 5f;

    [Tooltip("Distance to maintain from a focused object during focus transition and rotation.")]
    public float focusDistance = 2f;

    [Tooltip("Minimum allowed distance from the target (model or focused object).")]
    public float minDistance = 1f;

    [Tooltip("Maximum allowed distance from the target (model or focused object).")]
    public float maxDistance = 20f;

    [Tooltip("Current distance from the target, constrained between minDistance and maxDistance.")]
    public float currentDistance = 20f;
    #endregion

    #region Look-At Settings
    [Header("Look-At Settings")]
    [Tooltip("Height offset above the model to look at when not focused.")]
    public float lookAtHeight = 1f;

    [Tooltip("Height offset above the focused object to look at when focused.")]
    public float focusedLookAtHeight = 1f;
    #endregion

    #region Focus Settings
    [Header("Focus Settings")]
    [Tooltip("Default elevation angle (in degrees) from the equator when focusing on a child object.")]
    public float defaultFocusAngle = 45f;

    [Tooltip("Default elevation angle (in degrees) from the equator when resetting focus to the model (unused if resetPosition is used).")]
    public float defaultResetFocusAngle = 45f;
    #endregion

    #region Smoothing
    [Header("Smoothing")]
    [Tooltip("Speed of interpolation for smooth position and rotation transitions.")]
    public float smoothSpeed = 10f;
    #endregion

    #region Camera State
    [Header("Camera State")]
    [Tooltip("Offset vector from the target to the camera position, normalized to maintain distance.")]
    private Vector3 offset;

    [Tooltip("Flag indicating if the camera is transitioning to focus on a child object.")]
    public bool isFocusing = false;

    [Tooltip("Flag indicating if the camera is transitioning back to the reset position.")]
    private bool isResetting = false;

    [Tooltip("Default position to reset the camera to when unfocused, set at Start.")]
    private Vector3 resetPosition;

    [Tooltip("Default rotation to reset the camera to when unfocused, set at Start.")]
    private Quaternion resetRotation;

    [Tooltip("Target position for smooth camera movement.")]
    private Vector3 targetPosition;

    [Tooltip("Target rotation for smooth camera rotation.")]
    private Quaternion targetRotation;

    [Tooltip("Timer to ensure reset transition completes.")]
    private float resetTimer;
    #endregion

    #region Object Scaling
    [Header("Object Scaling")]
    [Tooltip("Scale factor applied to the focused object.")]
    [SerializeField] float FocusedScaleFactor;

    [Tooltip("Scale factor applied to unfocused objects.")]
    [SerializeField] float UnfocusedScaleFactor;
    #endregion

    #region Testing Mode
    [Header("Testing Mode")]
    [Tooltip("Enables testing mode to adjust game speed.")]
    public bool IsTesting;

    [Tooltip("Multiplier for Time.timeScale when in testing mode.")]
    public float SpeedFactor;
    #endregion

    #region Heart Object Camera Settings
    [System.Serializable]
    public class TagCameraSettings
    {
        public string tag;
        public Vector3 cameraPosition;
        public Vector3 cameraRotation;
    }

    [Header("Heart Object Camera Settings")]
    [Tooltip("Array of settings for special heart anatomy objects.")]
    public TagCameraSettings[] tagSettings;
    public bool isUIInteraction = false;
    private TagCameraSettings currentSettings;
    #endregion

    #region Initialization
    void Start()
    {
        if (IsTesting)
        {
            Time.timeScale *= SpeedFactor;
        }
        resetPosition = transform.position;
        resetRotation = transform.rotation;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        offset = (transform.position - model.position).normalized * currentDistance;
        targetPosition = transform.position;
        targetRotation = transform.rotation;
        isFocusing = false;
        isResetting = false;
        resetTimer = 0f;
        currentSettings = null;
    }
    #endregion

    #region Update
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isUIInteraction = IsPointerOverUI();
        }
        if (Input.GetMouseButtonUp(0))
        {
            isUIInteraction = false;
        }
        if (isFocusing) return; // Skip update during focusing transition

        if (!isUIInteraction)
        {
            if (focusedObject == null && !isFocusing && !isResetting && !IsPointerOverUI())
            {
                RotateAroundModel();
            }
            else if (focusedObject != null && !isFocusing && !IsPointerOverUI())
            {
                RotateAroundFocusedObject(); // Allow rotation for all focused objects
            }

            if (!IsPointerOverUI())
            {
                HandleZoom();
                if (!isFocusing && !isResetting)
                {
                    MaintainLookAtHeight();
                }
            }
        }
    }
    #endregion

    #region LateUpdate
    void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);

        if (isFocusing)
        {
            Vector3 desiredPosition;

            if (currentSettings != null)
            {
                desiredPosition = currentSettings.cameraPosition;
            }
            else
            {
                desiredPosition = focusedObject.position + offset.normalized * focusDistance;
            }

            targetPosition = desiredPosition;
            targetRotation = Quaternion.LookRotation(focusedObject.position - desiredPosition);

            if (Vector3.Distance(transform.position, desiredPosition) < 0.1f &&
                Quaternion.Angle(transform.rotation, targetRotation) < 1f)
            {
                isFocusing = false;
                currentDistance = Vector3.Distance(transform.position, focusedObject.position);
                offset = transform.position - focusedObject.position;
            }
        }
        else if (isResetting)
        {
            targetPosition = resetPosition;
            targetRotation = resetRotation;

            resetTimer += Time.deltaTime;
            if (Vector3.Distance(transform.position, targetPosition) < 0.1f || resetTimer > 1f)
            {
                isResetting = false;
                offset = (resetPosition - model.position).normalized * currentDistance;
                currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
                resetTimer = 0f;
                currentSettings = null;
            }
        }
        else if (focusedObject != null)
        {
            targetPosition = focusedObject.position + offset;
            targetRotation = Quaternion.LookRotation(focusedObject.position - targetPosition);
        }
    }
    #endregion

    #region Camera Movement
    void RotateAroundModel()
    {
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");
            // Added for Issue 1: Threshold to prevent small movements from clicks
            if (Mathf.Abs(mouseX) > 0.1f || Mathf.Abs(mouseY) > 0.1f)
            {
                float horizontal = mouseX * rotationSpeed;
                float vertical = mouseY * rotationSpeed;

                Quaternion horizontalRotation = Quaternion.AngleAxis(horizontal, Vector3.up);
                offset = horizontalRotation * offset;

                Vector3 verticalAxis = Vector3.Cross(offset, Vector3.up).normalized;
                Quaternion verticalRotation = Quaternion.AngleAxis(-vertical, verticalAxis);
                Vector3 newOffset = verticalRotation * offset;

                Vector3 direction = newOffset.normalized;
                if (direction.y < 0)
                {
                    direction.y = Mathf.Abs(direction.y);
                    newOffset = direction * currentDistance;
                }

                offset = newOffset.normalized * currentDistance;
                targetPosition = model.position + offset;
                targetRotation = Quaternion.LookRotation(model.position - targetPosition);
            }
        }
    }
    void RotateAroundFocusedObject()
    {
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");
            // Added for Issue 1: Threshold to prevent small movements from clicks
            if (Mathf.Abs(mouseX) > 0.1f || Mathf.Abs(mouseY) > 0.1f)
            {
                float horizontal = mouseX * rotationSpeed;
                float vertical = mouseY * rotationSpeed;

                Vector3 focusPoint = focusedObject.position;
                Quaternion horizontalRotation = Quaternion.AngleAxis(horizontal, Vector3.up);
                offset = horizontalRotation * offset;

                Vector3 verticalAxis = Vector3.Cross(offset, Vector3.up).normalized;
                Quaternion verticalRotation = Quaternion.AngleAxis(-vertical, verticalAxis);
                Vector3 newOffset = verticalRotation * offset;

                Vector3 direction = newOffset.normalized;
                if (direction.y < 0)
                {
                    direction.y = Mathf.Abs(direction.y);
                    newOffset = direction * currentDistance;
                }

                offset = newOffset.normalized * currentDistance;
                targetPosition = focusPoint + offset;
                targetRotation = Quaternion.LookRotation(focusPoint - targetPosition);
            }
        }
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            if (focusedObject != null)
            {
                float newDistance = currentDistance - scroll * zoomSpeed;
                currentDistance = Mathf.Clamp(newDistance, minDistance, maxDistance);

                Vector3 directionToTarget = offset.normalized;
                targetPosition = focusedObject.position + directionToTarget * currentDistance;
                offset = directionToTarget * currentDistance;
                targetRotation = Quaternion.LookRotation(focusedObject.position - targetPosition);
            }
            else
            {
                currentDistance -= scroll * zoomSpeed;
                currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
                offset = offset.normalized * currentDistance;
                targetPosition = model.position + offset;
                targetRotation = Quaternion.LookRotation(model.position - targetPosition);
            }
        }
    }

    public void CustomZoomOut(float amount)
    {
        currentDistance += amount;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        if (focusedObject != null)
        {
            Vector3 directionToTarget = offset.normalized;
            targetPosition = focusedObject.position + directionToTarget * currentDistance;
            offset = directionToTarget * currentDistance;
            targetRotation = Quaternion.LookRotation(focusedObject.position - targetPosition);
        }
        else
        {
            offset = offset.normalized * currentDistance;
            targetPosition = model.position + offset;
            targetRotation = Quaternion.LookRotation(model.position - targetPosition);
        }
    }

    private void MaintainLookAtHeight()
    {
        Transform target = focusedObject != null ? focusedObject : model;
        float height = focusedObject != null ? focusedLookAtHeight : lookAtHeight;
        Vector3 targetPoint = target.position + Vector3.up * height;
        Quaternion newRotation = Quaternion.LookRotation(targetPoint - targetPosition);
        if (Quaternion.Angle(targetRotation, newRotation) > 0.1f)
        {
            targetRotation = newRotation;
        }
    }
    #endregion

    #region Focus Methods
    public void FocusOnChild(Transform child)
    {
        if (focusedObject == child)
        {
            ResetFocus();
        }
        else
        {
            focusedObject = child;
            isFocusing = true;
            isResetting = false;

            ResetScale();
            child.transform.localScale = Vector3.one * FocusedScaleFactor;

            currentSettings = System.Array.Find(tagSettings, s => s.tag == child.tag);
            if (currentSettings != null)
            {
                targetPosition = currentSettings.cameraPosition;
                targetRotation = Quaternion.Euler(currentSettings.cameraRotation);
            }
            else
            {
                float angleRad = defaultFocusAngle * Mathf.Deg2Rad;
                Vector3 defaultDirection = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), -Mathf.Cos(angleRad)).normalized;
                offset = defaultDirection * focusDistance;
                targetPosition = focusedObject.position + offset;
                targetRotation = Quaternion.LookRotation(focusedObject.position - targetPosition);
                currentDistance = focusDistance;
            }
            offset = targetPosition - child.position;
            currentDistance = Vector3.Distance(targetPosition, child.position);
        }
    }

    public void ResetFocus()
    {
        focusedObject = null;
        targetPosition = resetPosition;
        targetRotation = resetRotation;
        offset = (resetPosition - model.position).normalized * currentDistance;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        isFocusing = false;
        isResetting = true;
        resetTimer = 0f;
        currentSettings = null;

        ResetScale();
    }

    void ResetScale()
    {
        Focus[] focusObjects = GameObject.FindObjectsByType<Focus>(FindObjectsSortMode.None);
        foreach (var focus in focusObjects)
        {
            focus.gameObject.transform.localScale = Vector3.one * UnfocusedScaleFactor;
        }
    }
    #endregion

    #region Utility
    bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
    #endregion
}