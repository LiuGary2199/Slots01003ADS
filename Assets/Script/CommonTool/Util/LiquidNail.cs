using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiquidNail
{
    public static string InjuryMyWan(double a)
    {
        string str = Math.Round(a, 2).ToString("f2");
        string language = I2.Loc.LocalizationManager.CurrentLanguage;
        if (language == "Russian" || language == "Portuguese (Brazil)")
            str = str.Replace(".", ",");
        return str;
    }

    public static double Tower(double a)
    {
        return Math.Round(a, SyntaxLegacy.TowerDragon);
    }
}
