using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipsManager : MonoBehaviour
{
    public static TipsManager instance;
    private void Awake()
    {
        instance = this;
        ResetAllLabels();
    }

    public Image[] AllTipsLabelImages;
    public Sprite DefaultSprite;
    public Sprite HighlightSprite;


    public List<Renderer> sphere;
    public Material first;

    public void ResetAllLabels()
    {
        foreach(var i in AllTipsLabelImages)
        {
            if(i.transform.parent.gameObject.activeInHierarchy)
            {
                i.sprite = DefaultSprite;
                if (i.transform.parent.GetComponent<LineRenderer>() != null)
                {
                    i.transform.parent.GetComponent<LineRenderer>().startColor = new Color(0.55f, 0.55f, 0.55f, 1f);
                    i.transform.parent.GetComponent<LineRenderer>().endColor = new Color(0.55f, 0.55f, 0.55f, 1f);
                }
              //  i.transform.parent.transform.GetChild(1).GetChild(0).GetComponent<Image>().color = new Color(1, 1, 1, 1);
            }
        }

        foreach (var s in sphere)
        {
            s.material = first;
        }
    }
    public void SetThisActive(Image image)
    {
        image.sprite = HighlightSprite;
    }
}