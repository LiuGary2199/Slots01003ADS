using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythBlueMortise : MonoNighttime<MythBlueMortise>
{
    public List<Sprite> Stay_BlueQuick;
    protected override void Awake()
    {
        base.Awake();
    }

    /// <summary>
    /// ��ȡ�ߵ�ͼƬ
    /// </summary>
    public Sprite VasMythBlueIndigo(int index)
    {
        return index >= Stay_BlueQuick.Count ? Stay_BlueQuick[0] : Stay_BlueQuick[index];
    }
}
