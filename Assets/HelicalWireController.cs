using UnityEngine;
using UnityEngine.UI;

public class HelicalWireController : MonoBehaviour
{
    public Slider lengthSlider; // Assign the length slider in the Inspector
    public Slider thicknessSlider; // Assign the thickness slider in the Inspector
    public Transform cylinderTransform; // Assign the cylinder transform in the Inspector

    // Cylinder dimensions (adjust these based on your cylinder's scale)
    public float cylinderRadius = 0.5f; // Default cylinder radius in Unity units (meters)
    public float cylinderHeight = 2f; // Default cylinder height in Unity units (meters)

    // Line Renderer settings
    public int pointsPerWrap = 20; // Number of points per full wrap (for smoothness)
    private LineRenderer lineRenderer;
    private float currentLength = 30f; // Initial length in cm
    private float currentThickness = 4f; // Initial thickness in mm

    void Start()
    {
        // Get the Line Renderer component
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0; // Start with no points

        // Set initial slider values
        lengthSlider.value = currentLength;
        thicknessSlider.value = currentThickness;

        // Add listeners to sliders
        lengthSlider.onValueChanged.AddListener(UpdateWireLength);
        thicknessSlider.onValueChanged.AddListener(UpdateWireThickness);

        // Set initial thickness and draw the wire
        UpdateWireThickness(currentThickness);
        UpdateWireLength(currentLength);
    }

    void UpdateWireLength(float newLength)
    {
        Debug.Log($"UpdateWireLength called with newLength: {newLength}");
        currentLength = newLength;

        // Convert length from cm to meters (since Unity uses meters)
        float lengthInMeters = currentLength / Offset1;

        // Calculate the number of wraps based on the length
        float circumference = 2 * Mathf.PI * cylinderRadius;
        float totalWraps = lengthInMeters / circumference;
        Debug.Log($"Total wraps: {totalWraps}");

        // Calculate the total number of points for the Line Renderer
        int totalPoints = Mathf.FloorToInt(totalWraps * pointsPerWrap);
        Debug.Log($"Setting positionCount to: {totalPoints}");
        lineRenderer.positionCount = totalPoints;

        // Generate the helical path
        for (int i = 0; i < totalPoints; i++)
        {
            float t = (float)i / pointsPerWrap;
            float angle = t * 2 * Mathf.PI;
            float height = (t / totalWraps) * cylinderHeight;

            float x = cylinderRadius * Mathf.Cos(angle);
            float z = cylinderRadius * Mathf.Sin(angle);
            float y = height - (cylinderHeight / 2f);

            lineRenderer.SetPosition(i, cylinderTransform.position + new Vector3(x, y, z));
        }
    }
    public float Offset;
    public float Offset1;
    void UpdateWireThickness(float newThickness)
    {
        Debug.Log($"UpdateWireThickness called with newThickness: {newThickness}");
        currentThickness = newThickness;
        float thicknessInMeters = currentThickness / Offset;
        Debug.Log($"Setting LineRenderer width to: {thicknessInMeters}");
        lineRenderer.startWidth = thicknessInMeters;
        lineRenderer.endWidth = thicknessInMeters;
    }

   
}