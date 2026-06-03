using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropEffect : MonoBehaviour
{
    public GameObject drop1;

    public void DropIntoBeaker() {
        drop1.SetActive(true);
    }public void DropIOffBeaker() {
        drop1.SetActive(false);
    }
}
