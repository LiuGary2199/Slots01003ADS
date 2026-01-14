/***
 * 
 * 音乐管理器
 * 
 * **/
using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaiseThe : MonoNighttime<RaiseThe>
{
    //音频组件管理队列的对象
    private ChileHungerSeedy ChileSeedy;
    // 用于播放背景音乐的音乐源
    private AudioSource m_bgRaise= null;
    //播放音效的音频组件管理列表
    private List<AudioSource> WorkChileHungerStay;
    //检查已经播放的音频组件列表中没有播放的组件的更新频率
    private float NaiveNonsense= 2f;
    //背景音乐开关
    private bool _OxRaiseDecide;
    //音效开关
    private bool _HammerRaiseDecide;
    //音乐音量
    private float _OxUnreal= 1f;
    //音效音量
    private float _HammerUnreal= 1f;
    string BGM_Hoof= "";

    public Dictionary<string, ChileOften> ChileEinkornQuit;

    // 控制背景音乐音量大小
    public float OxUnreal    {
        get
        {
            return OxRaiseDecide ? TaxUnreal(BGM_Hoof) : 0f;
        }
        set
        {
            _OxUnreal = value;
            //背景音乐开的状态下，声音随控制调节
        }
    }

    //控制音效音量的大小
    public float HammerCorpus    {
        get { return _HammerUnreal; }
        set
        {
            _HammerUnreal = value;
            YewAllHammerUnreal();
        }
    }
    //控制背景音乐开关
    public bool OxRaiseDecide    {
        get
        {

            _OxRaiseDecide = ShipCoalMortise.VasMain("_BgMusicSwitch");
            return _OxRaiseDecide;
        }
        set
        {
            if (m_bgRaise)
            {
                _OxRaiseDecide = value;
                ShipCoalMortise.YewMain("_BgMusicSwitch", _OxRaiseDecide);
                m_bgRaise.volume = OxUnreal;
            }
        }
    }
    public void SayBgmAdeptOddWish()
    {
        m_bgRaise.volume = 0;
    }
    public void SaySewRefinerOddWish()
    {
        m_bgRaise.volume = OxUnreal;
    }
    //控制音效开关
    public bool HammerRaiseDecide    {
        get
        {
            _HammerRaiseDecide = ShipCoalMortise.VasMain("_EffectMusicSwitch");
            return _HammerRaiseDecide;
        }
        set
        {
            _HammerRaiseDecide = value;
            ShipCoalMortise.YewMain("_EffectMusicSwitch", _HammerRaiseDecide);

        }
    }
    public RaiseThe()
    {
        WorkChileHungerStay = new List<AudioSource>();
    }
    protected override void Awake()
    {
        if (!PlayerPrefs.HasKey("first_music_setBool") || !ShipCoalMortise.VasMain("first_music_set"))
        {
            ShipCoalMortise.YewMain("first_music_set", true);
            ShipCoalMortise.YewMain("_BgMusicSwitch", true);
            ShipCoalMortise.YewMain("_EffectMusicSwitch", true);
        }
        ChileSeedy = new ChileHungerSeedy(this);

        TextAsset json = Resources.Load<TextAsset>("Audio/AudioInfo");
        ChileEinkornQuit = JsonMapper.ToObject<Dictionary<string, ChileOften>>(json.text);
    }
    private void Start()
    {
        StartCoroutine(nameof(NaiveNoSumChileMechanize));
    }
    /// <summary>
    /// 定时检查没有使用的音频组件并回收
    /// </summary>
    /// <returns></returns>
    IEnumerator NaiveNoSumChileMechanize()
    {
        while (true)
        {
            //定时更新
            yield return new WaitForSeconds(NaiveNonsense);
            for (int i = 0; i < WorkChileHungerStay.Count; i++)
            {
                //防止数据越界
                if (i < WorkChileHungerStay.Count)
                {
                    //确保物体存在
                    if (WorkChileHungerStay[i])
                    {
                        //音频为空或者没有播放为返回队列条件
                        if ((WorkChileHungerStay[i].clip == null || !WorkChileHungerStay[i].isPlaying))
                        {
                            //返回队列
                            ChileSeedy.NoSumChileMechanize(WorkChileHungerStay[i]);
                            //从播放列表中删除
                            WorkChileHungerStay.Remove(WorkChileHungerStay[i]);
                        }
                    }
                    else
                    {
                        //移除在队列中被销毁但是是在list中存在的垃圾数据
                        WorkChileHungerStay.Remove(WorkChileHungerStay[i]);
                    }
                }

            }
        }
    }
    /// <summary>
    /// 设置当前播放的所有音效的音量
    /// </summary>
    private void YewAllHammerUnreal()
    {
        for (int i = 0; i < WorkChileHungerStay.Count; i++)
        {
            if (WorkChileHungerStay[i] && WorkChileHungerStay[i].isPlaying)
            {
                WorkChileHungerStay[i].volume = _HammerRaiseDecide ? _HammerUnreal : 0f;
            }
        }
    }
    /// <summary>
    /// 播放背景音乐，传进一个音频剪辑的name
    /// </summary>
    /// <param name="bgName"></param>
    /// <param name="restart"></param>
    private void WorkOxVary(object bgName, bool restart = false)
    {

        BGM_Hoof = bgName.ToString();
        if (m_bgRaise == null)
        {
            //拿到一个音频组件  背景音乐组件在某一时间段唯一存在
            m_bgRaise = ChileSeedy.VasChileMechanize();
            //开启循环
            m_bgRaise.loop = true;
            //开始播放
            m_bgRaise.playOnAwake = false;
            //加入播放列表
            //PlayAudioSourceList.Add(m_bgMusic);
        }

        if (!OxRaiseDecide)
        {
            m_bgRaise.volume = 0;
        }

        //定义一个空的字符串
        string curBgName = string.Empty;
        //如果这个音乐源的音频剪辑不为空的话
        if (m_bgRaise.clip != null)
        {
            //得到这个音频剪辑的name
            curBgName = m_bgRaise.clip.name;
        }

        // 根据用户的音频片段名称, 找到AuioClip, 然后播放,
        //ResourcesMgr是提前定义好的查找音频剪辑对应路径的单例脚本，并动态加载出来
        AudioClip clip = Resources.Load<AudioClip>(ChileEinkornQuit[BGM_Hoof].filePath);
        if (SyntaxNail.MeBluff())
        {
            if (clip.name == "bgm")
                clip = Resources.Load<AudioClip>("Audio/SceneMusic/NightClubBgm");
        }
        //如果找到了，不为空
        if (clip != null)
        {
            //如果这个音频剪辑已经复制给类音频源，切正在播放，那么直接跳出
            if (clip.name == curBgName && !restart)
            {
                return;
            }
            //否则，把改音频剪辑赋值给音频源，然后播放
            m_bgRaise.clip = clip;
            m_bgRaise.volume = OxUnreal;
            m_bgRaise.Play();
        }
        else
        {
            //没找到直接报错
            // 异常, 调用写日志的工具类.
            //UnityEngine.Debug.Log("没有找到音频片段");
            if (m_bgRaise.isPlaying)
            {
                m_bgRaise.Stop();
            }
            m_bgRaise.clip = null;
        }
    }
    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="effectName"></param>
    /// <param name="defAudio"></param>
    /// <param name="volume"></param>
    private void WorkHammerVary(object effectName, bool defAudio = true, float volume = 1f, bool loop = false)
    {
        if (!HammerRaiseDecide)
        {
            return;
        }
        //获取音频组件
        AudioSource m_effectMusic = ChileSeedy.VasChileMechanize();
        if (m_effectMusic.isPlaying)
        {
            //Debug.Log("-------------------------------当前音效正在播放,直接返回");
            return;
        };
        m_effectMusic.loop = false;
        m_effectMusic.playOnAwake = false;
        m_effectMusic.volume = TaxUnreal(effectName.ToString());
        //Debug.Log(m_effectMusic.volume);
        //根据查找路径加载对应的音频剪辑
        AudioClip clip = Resources.Load<AudioClip>(ChileEinkornQuit[effectName.ToString()].filePath);
        //如果为空的话，直接报错，然后跳出
        if (clip == null)
        {
            //UnityEngine.Debug.Log("没有找到音效片段");
            //没加入播放列表直接返回给队列
            ChileSeedy.NoSumChileMechanize(m_effectMusic);
            return;
        }
        m_effectMusic.clip = clip;
        //加入播放列表
        WorkChileHungerStay.Add(m_effectMusic);
        //否则，就是clip不为空的话，如果defAudio=true，直接播放
        if (defAudio)
        {
            if (!loop)
                m_effectMusic.PlayOneShot(clip, volume);
            else
                m_effectMusic.Play();
        }
        else
        {
            //指定点播放
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        }
    }

    //播放各种音频剪辑的调用方法，MusicType是提前写好的存放各种音乐名称的枚举类，便于外面直接调用
    public void WorkOx(RaiseCold.UIMusic bgName, bool restart = false)
    {
        WorkOxVary(bgName, restart);
    }

    public void WorkOx(RaiseCold.SceneMusic bgName, bool restart = false)
    {
        WorkOxVary(bgName, restart);
    }

    private void TrimHammerVary(object effectName)
    {
        /*if (!EffectMusicSwitch)
        {
            return;
        }*/
        for (int i = 0; i < WorkChileHungerStay.Count; i++)
        {

            if (WorkChileHungerStay[i].clip.name == ChileEinkornQuit[effectName.ToString()].filePath.Replace("Audio/UIMusic/", ""))
            {
                WorkChileHungerStay[i].Stop();
            }
        }
    }
    //播放各种音频剪辑的调用方法，MusicType是提前写好的存放各种音乐名称的枚举类，便于外面直接调用
    public void WorkHammer(RaiseCold.UIMusic effectName, bool defAudio = true, float volume = 1f, bool loop = false)
    {
        WorkHammerVary(effectName, defAudio, volume);
    }

    public void WorkHammer(RaiseCold.SceneMusic effectName, bool defAudio = true, float volume = 1f, bool loop = false)
    {
        WorkHammerVary(effectName, defAudio, volume);
    }
    float TaxUnreal(string name)
    {
        if (ChileEinkornQuit == null)
        {
            TextAsset json = Resources.Load<TextAsset>("Audio/AudioInfo");
            ChileEinkornQuit = JsonMapper.ToObject<Dictionary<string, ChileOften>>(json.text);
        }

        if (ChileEinkornQuit.ContainsKey(name))
        {
            return (float)ChileEinkornQuit[name].volume;

        }
        else
        {
            return 1;
        }
    }
    public void TrimHammer(RaiseCold.UIMusic effectName)
    {
        TrimHammerVary(effectName);
    }

}