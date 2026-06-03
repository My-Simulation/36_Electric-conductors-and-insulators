using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LookAt_LOR : MonoBehaviour
{
    public bool isLeft;
    public Laser LaserLight;
    void Start()
    {
        LookAtCamera();
    }

    void Update()
    {
        LookAtCamera();
    }

    private void LookAtCamera()
    {
        if (Camera.main != null)
        {
            if(isLeft)
            {
                transform.position = LaserLight.LeftCenterPos;
            }
            else
            {
                transform.position = LaserLight.RightCenterPos;
            }

        }
        else
        {
            Debug.LogWarning("No main camera found in the scene. Please tag a camera as 'MainCamera'.");
        }
    }
}