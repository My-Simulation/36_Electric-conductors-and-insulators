using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineConnecter : MonoBehaviour
{
    public Transform targetModel;
    public Transform anotherTargetModel; // New variable for the second target model
    private Transform transformLabel;
    public Transform anotherTransformLabel; // New variable for the second target label
    private LineRenderer lineRenderer;
    // Start is called before the first frame update
    void Start()
    {
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        // Basic LineRenderer setup (same as original)
        lineRenderer.startWidth = 0.01f;
        lineRenderer.endWidth = 0.01f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.gray;
        lineRenderer.endColor = Color.gray;
        lineRenderer.positionCount = 2; // Set to 2 for a straight line
    }

    // Update is called once per frame
    private void Update()
    {
        if (targetModel != null && anotherTargetModel != null && lineRenderer != null)
        {
            // Update line positions from one target model to another
            lineRenderer.SetPosition(0, targetModel.position);
            lineRenderer.SetPosition(1, anotherTargetModel.position);
        }
    }
}
