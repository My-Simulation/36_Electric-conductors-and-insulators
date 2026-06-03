using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LabelBoxHandler : MonoBehaviour
{
    public TMP_Text InfoText;
    public TMP_Text InfoText1;
    RectTransform rt;
    public void Initialise(string _info, string _info1)
    {
        InfoText.text = _info;
        InfoText1.text = _info1;
        rt = GetComponent<RectTransform>();
    }
    void Update()
    {
      //  float height = rt.sizeDelta.y;
      // rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -height / 2);

    }
}