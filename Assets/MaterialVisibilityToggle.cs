using UnityEngine;

public class MaterialVisibilityToggle : MonoBehaviour
{
    // References to the two GameObjects defining the range
    public GameObject pointA;
    public GameObject pointB;

    private Renderer rend;
    private float xMin;
    private float xMax;


    void Start()
    {
        // Get the Renderer component
        rend = GetComponent<Renderer>();
        if (rend == null)
        {
            Debug.LogError("No Renderer found on this GameObject!");
            enabled = false;
            return;
        }

        // Ensure pointA and pointB are assigned
        if (pointA == null || pointB == null)
        {
            Debug.LogError("pointA or pointB is not assigned!");
            enabled = false;
            return;
        }

        // Calculate the range based on the x-positions of pointA and pointB
        float xA = pointA.transform.position.x;
        float xB = pointB.transform.position.x;
        xMin = Mathf.Min(xA, xB);
        xMax = Mathf.Max(xA, xB);
    }

    void Update()
    {
        // Get the current position of this GameObject
        Vector3 pos = transform.position;

        // Check if the x-position is between xMin and xMax
        if (pos.x > xMin && pos.x < xMax)
        {
            rend.enabled = false; // Material becomes invisible
        }
        else
        {
            rend.enabled = true;  // Material becomes visible
        }
    }
}