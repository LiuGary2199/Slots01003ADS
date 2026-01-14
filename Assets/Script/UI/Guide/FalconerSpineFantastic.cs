using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// �¼���͸
/// </summary>
public class FalconerSpineFantastic : MonoBehaviour, ICanvasRaycastFilter
{
    private Image SproutQuick;
    public void YewLimnerQuick(Image target)
    {
        SproutQuick = target;
    }
    public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
    {
        if (SproutQuick == null)
        {
            return true;
        }
        return !RectTransformUtility.RectangleContainsScreenPoint(SproutQuick.rectTransform, sp, eventCamera);
    }
}