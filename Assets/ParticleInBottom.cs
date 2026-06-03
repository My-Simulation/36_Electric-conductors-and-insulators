using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleInBottom : MonoBehaviour
{

    public GameObject ParticleBottom;

    public void OnParticle()
    {
        ParticleBottom.SetActive(true);
    }
}
