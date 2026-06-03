using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Offset : MonoBehaviour
{
    public Renderer objectRenderer; // Assign the object's renderer in the Inspector
    public float speed = 1.0f; // Speed of the offset change
    private Material material;

    void Start()
    {
        // Get the material from the renderer
        material = objectRenderer.material;
    }

    void Update()
    {
        // Calculate the new offset (e.g., scrolling horizontally)
        float offset = Time.time * speed;

        // Apply the offset to the material's main texture
        material.mainTextureOffset = new Vector2(offset, 0);
    }
}