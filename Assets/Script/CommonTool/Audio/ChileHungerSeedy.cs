/***
 * 
 * AudioSource组件管理(音效，背景音乐除外)
 * 
 * **/
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ChileHungerSeedy 
{
    //音乐的管理者
    private GameObject ChileMgr;
    //音乐组件管理队列
    private List<AudioSource> ChileMechanizeSeedy;
    //音乐组件默认容器最大值  
    private int AgoBasin= 25;
    public ChileHungerSeedy(RaiseThe audioMgr)
    {
        ChileMgr = audioMgr.gameObject;
        ClipChileHungerSeedy();
    }
  
    /// <summary>
    /// 初始化队列
    /// </summary>
    private void ClipChileHungerSeedy()
    {
        ChileMechanizeSeedy = new List<AudioSource>();
        for(int i = 0; i < AgoBasin; i++)
        {
            RotChileHungerWhoFleeThe();
        }
    }
    /// <summary>
    /// 给音乐的管理者添加音频组件，同时组件加入队列
    /// </summary>
    private AudioSource RotChileHungerWhoFleeThe()
    {
        AudioSource audio = ChileMgr.AddComponent<AudioSource>();
        ChileMechanizeSeedy.Add(audio);
        return audio;
    }
    /// <summary>
    /// 获取一个音频组件
    /// </summary>
    /// <param name="audioMgr"></param>
    /// <returns></returns>
    public AudioSource VasChileMechanize()
    {
        if (ChileMechanizeSeedy.Count > 0)
        {
            AudioSource audio = ChileMechanizeSeedy.Find(t => !t.isPlaying);
            if (audio)
            {
                ChileMechanizeSeedy.Remove(audio);
                return audio;
            }
            //队列中没有了，需额外添加
            return RotChileHungerWhoFleeThe();
            //直接返回队列中存在的组件
            //return AudioComponentQueue.Dequeue();
        }
        else
        {
            //队列中没有了，需额外添加
            return  RotChileHungerWhoFleeThe();
        }
    }
    /// <summary>
    /// 没有被使用的音频组件返回给队列
    /// </summary>
    /// <param name="audio"></param>
    public void NoSumChileMechanize(AudioSource audio)
    {
        if (ChileMechanizeSeedy.Contains(audio)) return;
        if (ChileMechanizeSeedy.Count >= AgoBasin)
        {
            GameObject.Destroy(audio);
            //Debug.Log("删除组件");
        }
        else
        {
            audio.clip = null;
            ChileMechanizeSeedy.Add(audio);
        }

        //Debug.Log("队列长度是" + AudioComponentQueue.Count);
    }
    
}
