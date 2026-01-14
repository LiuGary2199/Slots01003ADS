using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HatchMortise : MonoBehaviour
{
    public static HatchMortise Instance;
[UnityEngine.Serialization.FormerlySerializedAs("SlotSpriteArray")]    public Sprite[] MythIndigoFlush;
[UnityEngine.Serialization.FormerlySerializedAs("NumberSpriteArray")]
    public Sprite[] LiquidIndigoFlush;
[UnityEngine.Serialization.FormerlySerializedAs("SlotLuckyCardSpriteArray")]
    public Sprite[] MythStintZoneIndigoFlush;
[UnityEngine.Serialization.FormerlySerializedAs("SlotMiniGameSpriteArray")]
    public Sprite[] MythSongWishIndigoFlush;
    private void Awake()
    {
        Instance = this;
    }

    public Sprite VasWormIndigo(int index)
    {
        if (index < MythIndigoFlush.Length)
        {
            return MythIndigoFlush[index];
        }
        return MythIndigoFlush[0];
    }
}
