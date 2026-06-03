using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndianFontCorrector;
public class OdiaConverter : Converter
{
    public override bool Init()
    {
        Language = Language.Odia;
        return LoadAttributesTelugu("OdiaReplacement");
    }
    public override string Convert(string text)
    {
        string Value = text;
        return Value;
    }
}
