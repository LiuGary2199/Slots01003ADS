using Spine.Unity;
using UnityEngine;

public class FiveWorkBrick : MonoBehaviour
{
    private SkeletonGraphic Brick;
[UnityEngine.Serialization.FormerlySerializedAs("OnceAnimName")]    public string SageHerdHoof;
[UnityEngine.Serialization.FormerlySerializedAs("OnceAnimTime")]    public float SageHerdWish;
[UnityEngine.Serialization.FormerlySerializedAs("LoopAnimName")]    public string ArchHerdHoof;

    private void OnEnable()
    {
        Brick = GetComponent<SkeletonGraphic>();
        Brick.startingLoop = false;
        Brick.SetAnim(SageHerdHoof, false);
        CancelInvoke(nameof(YewArchHerd));
        Invoke(nameof(YewArchHerd), SageHerdWish);
    }
    void YewArchHerd()
    {
        Brick.SetAnim(ArchHerdHoof, true);
        Brick.startingLoop = true;
    }
}