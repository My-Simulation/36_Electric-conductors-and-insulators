using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animationSoil : MonoBehaviour
{
    [SerializeField] private GameObject particleObject; // Reference to the GameObject with the ParticleSystem
    [SerializeField] private Material initialMaterial;  // Material for the initial state
    [SerializeField] private Material glowMaterial;     // Material for the glowing state

    private ParticleSystem particleSystem;              // Reference to the ParticleSystem component
    private ParticleSystemRenderer particleRenderer;    // Reference to the ParticleSystemRenderer

    // Start is called before the first frame update
    void Start()
    {
        // Get the ParticleSystem component from the particleObject
        if (particleObject != null)
        {
            particleSystem = particleObject.GetComponent<ParticleSystem>();
            particleRenderer = particleObject.GetComponent<ParticleSystemRenderer>();

            if (particleSystem == null)
            {
                Debug.LogError("No ParticleSystem found on the particleObject!");
            }
            if (particleRenderer == null)
            {
                Debug.LogError("No ParticleSystemRenderer found on the particleObject!");
            }
        }
        else
        {
            Debug.LogError("ParticleObject is not assigned in the Inspector!");
        }

        // Set the initial material when the object starts
        SetInitialMaterial();
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Function to set the initial material
    public void SetInitialMaterial()
    {
        if (particleRenderer != null && initialMaterial != null)
        {
            particleRenderer.material = initialMaterial;
            Debug.Log("Initial material set on particle system.");
        }
        else
        {
            Debug.LogWarning("Cannot set initial material. Check if particleRenderer or initialMaterial is assigned.");
        }
    }

    // Function to change to the glow material
    public void ChangeToGlowMaterial()
    {
        if (particleRenderer != null && glowMaterial != null)
        {
            particleRenderer.material = glowMaterial;
            Debug.Log("Glow material set on particle system.");
        }
        else
        {
            Debug.LogWarning("Cannot set glow material. Check if particleRenderer or glowMaterial is assigned.");
        }
    }
}