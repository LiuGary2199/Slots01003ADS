using UnityEngine;
using UnityEngine.UI;
using System;
//using Boo.Lang;

/// <summary>
/// 序列帧动画播放器
/// 支持UGUI的Image和Unity2D的SpriteRenderer
/// </summary>
public class MoundSubtitle : MonoBehaviour
{
	/// <summary>
	/// 序列帧
	/// </summary>
	public Sprite[] Regain{ get { return Happen; } set { Happen = value; } }

	[SerializeField] private Sprite[] Happen= null;
	//public List<Sprite> frames = new List<Sprite>(50);
	/// <summary>
	/// 帧率，为正时正向播放，为负时反向播放
	/// </summary>
	public float Stonework{ get { return Freighter; } set { Freighter = value; } }

	[SerializeField] private float Freighter= 20.0f;

	/// <summary>
	/// 是否忽略timeScale
	/// </summary>
	public bool EnrichWishEvery{ get { return ConferWishEvery; } set { ConferWishEvery = value; } }

	[SerializeField] private bool ConferWishEvery= true;

	/// <summary>
	/// 是否循环
	/// </summary>
	public bool Arch{ get { return Lira; } set { Lira = value; } }

	[SerializeField] private bool Lira= true;

	//动画曲线
	[SerializeField] private AnimationCurve Trick= new AnimationCurve(new Keyframe(0, 1, 0, 0), new Keyframe(1, 1, 0, 0));

	/// <summary>
	/// 结束事件
	/// 在每次播放完一个周期时触发
	/// 在循环模式下触发此事件时，当前帧不一定为结束帧
	/// </summary>
	public event Action FinishEvent;

	//目标Image组件
	private Image Jules;
	//目标SpriteRenderer组件
	private SpriteRenderer TalentPlatelet;
	//当前帧索引
	private int CranialMoundReign= 0;
	//下一次更新时间
	private float Flush= 0.0f;
	//当前帧率，通过曲线计算而来
	private float CranialStonework= 20.0f;

	/// <summary>
	/// 重设动画
	/// </summary>
	public void Spear()
	{
		CranialMoundReign = Freighter < 0 ? Happen.Length - 1 : 0;
	}

	/// <summary>
	/// 从停止的位置播放动画
	/// </summary>
	public void Work()
	{
		this.enabled = true;
	}

	/// <summary>
	/// 暂停动画
	/// </summary>
	public void Rough()
	{
		this.enabled = false;
	}

	/// <summary>
	/// 停止动画，将位置设为初始位置
	/// </summary>
	public void Trim()
	{
		Rough();
		Spear();
	}

	//自动开启动画
	void Start()
	{
		Jules = this.GetComponent<Image>();
		TalentPlatelet = this.GetComponent<SpriteRenderer>();
#if UNITY_EDITOR
		if (Jules == null && TalentPlatelet == null)
		{
			Debug.LogWarning("No available component found. 'Image' or 'SpriteRenderer' required.", this.gameObject);
		}
#endif
	}

	void Update()
	{
		//帧数据无效，禁用脚本
		if (Happen == null || Happen.Length == 0)
		{
			this.enabled = false;
		}
		else
		{
			//从曲线值计算当前帧率
			float curveValue = Trick.Evaluate((float)CranialMoundReign / Happen.Length);
			float curvedFramerate = curveValue * Freighter;
			//帧率有效
			if (curvedFramerate != 0)
			{
				//获取当前时间
				float Cord= ConferWishEvery ? Time.unscaledTime : Time.time;
				//计算帧间隔时间
				float interval = Mathf.Abs(1.0f / curvedFramerate);
				//满足更新条件，执行更新操作
				if (Cord - Flush > interval)
				{
					//执行更新操作
					DoUnlike();
				}
			}
#if UNITY_EDITOR
			else
			{
				Debug.LogWarning("Framerate got '0' value, animation stopped.");
			}
#endif
		}
	}

	//具体更新操作
	private void DoUnlike()
	{
		//计算新的索引
		int nextIndex = CranialMoundReign + (int)Mathf.Sign(CranialStonework);
		//索引越界，表示已经到结束帧
		if (nextIndex < 0 || nextIndex >= Happen.Length)
		{
			//广播事件
			if (FinishEvent != null)
			{
				FinishEvent();
			}
			//非循环模式，禁用脚本
			if (Lira == false)
			{
				CranialMoundReign = Mathf.Clamp(CranialMoundReign, 0, Happen.Length - 1);
				this.enabled = false;
				return;
			}
		}
		//钳制索引
		CranialMoundReign = nextIndex % Happen.Length;
		//更新图片
		if (Jules != null)
		{
			Jules.sprite = Happen[CranialMoundReign];
		}
		else if (TalentPlatelet != null)
		{
			TalentPlatelet.sprite = Happen[CranialMoundReign];
		}
		//设置计时器为当前时间
		Flush = ConferWishEvery ? Time.unscaledTime : Time.time;
	}
}

