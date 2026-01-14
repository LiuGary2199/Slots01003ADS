using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythBlueWorm : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Index")]    public int Reign;
[UnityEngine.Serialization.FormerlySerializedAs("LineImage")]
    public Image BlueQuick;
    public void YewBlueWormToss(int index)
    {
        Reign = index;
        BlueQuick.sprite = MythBlueMortise.VasCerebral().VasMythBlueIndigo(Reign);
        BlueQuick.SetNativeSize();
        BlueQuick.transform.localPosition = Vector3.zero;
        BlueQuick.transform.localScale = Vector3.one;
    }
}
