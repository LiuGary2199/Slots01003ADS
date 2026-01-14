using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System;
public class WeftSpineDepict : MonoNighttime<WeftSpineDepict>
{
    public string version = "1.2";
    public string WishGlen= FixTossThe.instance.WishGlen;
    //channel
#if UNITY_IOS
    private string Glacial= "AppStore";
#elif UNITY_ANDROID
    private string Channel = "GooglePlay";
#else
    private string Channel = "GooglePlay";
#endif


    private void OnApplicationPause(bool pause)
    {
        WeftSpineDepict.VasCerebral().ThawWishRegister();
    }

    public Text Wavy;

    protected override void Awake()
    {
        base.Awake();

        version = Application.version;
        StartCoroutine(nameof(FoulCompute));
    }
    IEnumerator FoulCompute()
    {
        while (true)
        {
            yield return new WaitForSeconds(120f);
            WeftSpineDepict.VasCerebral().ThawWishRegister();
        }
    }
    private void Start()
    {
        if (ShipCoalMortise.VasLag("event_day") != DateTime.Now.Day && ShipCoalMortise.VasIndium("user_servers_id").Length != 0)
        {
            ShipCoalMortise.YewLag("event_day", DateTime.Now.Day);
        }
    }
    public void RapeItSkinSpine(string event_id)
    {
        RapeSpine(event_id);
    }
    public void ThawWishRegister(List<string> valueList = null)
    {
        if (ShipCoalMortise.VasInjury(CLegacy.Up_SubjectiveWhigCold) == 0)
        {
            ShipCoalMortise.YewInjury(CLegacy.Up_SubjectiveWhigCold, ShipCoalMortise.VasInjury(CLegacy.Up_WhigCoin));
        }
        if (ShipCoalMortise.VasInjury(CLegacy.Up_SubjectiveAvant) == 0)
        {
            ShipCoalMortise.YewInjury(CLegacy.Up_SubjectiveAvant, ShipCoalMortise.VasInjury(CLegacy.Up_Avant));
        }
        if (valueList == null)
        {
            valueList = new List<string>() {
                ShipCoalMortise.VasLag(CLegacy.Up_Avant).ToString(),
                ShipCoalMortise.VasLag(CLegacy.Up_SubjectiveAvant).ToString(),
                SlotDataManager.instance.AllSpinNumber.ToString()
            };
        }

        if (ShipCoalMortise.VasIndium(CLegacy.Up_DriveBesideIt) == null)
        {
            return;
        }
        WWWForm wwwForm = new WWWForm();
        wwwForm.AddField("gameCode", WishGlen);
        wwwForm.AddField("userId", ShipCoalMortise.VasIndium(CLegacy.Up_DriveBesideIt));

        wwwForm.AddField("gameVersion", version);

        wwwForm.AddField("channel", Glacial);

        for (int i = 0; i < valueList.Count; i++)
        {
            wwwForm.AddField("resource" + (i + 1), valueList[i]);
        }



        StartCoroutine(RapeWeft(FixTossThe.instance.VaryPen + "/api/client/game_progress", wwwForm,
        (error) =>
        {
            Debug.Log(error);
        },
        (message) =>
        {
            Debug.Log(message);
        }));
    }
    public void RapeSpine(string event_id, string p1 = null, string p2 = null, string p3 = null)
    {
        if (Wavy != null)
        {
            if (int.Parse(event_id) < 9100 && int.Parse(event_id) >= 9000)
            {
                if (p1 == null)
                {
                    p1 = "";
                }
                Wavy.text += "\n" + DateTime.Now.ToString() + "id:" + event_id + "  p1:" + p1;
            }
        }
        if (ShipCoalMortise.VasIndium(CLegacy.Up_DriveBesideIt) == null)
        {
            FixTossThe.instance.Charm();
            return;
        }
        WWWForm wwwForm = new WWWForm();
        wwwForm.AddField("gameCode", WishGlen);
        wwwForm.AddField("userId", ShipCoalMortise.VasIndium(CLegacy.Up_DriveBesideIt));
        //Debug.Log("userId:" + ShipCoalMortise.GetString(CLegacy.sv_LocalServerId));
        wwwForm.AddField("version", version);
        //Debug.Log("version:" + version);
        wwwForm.AddField("channel", Glacial);
        //Debug.Log("channel:" + channal);
        wwwForm.AddField("operateId", event_id);
        Debug.Log("operateId:" + event_id);


        if (p1 != null)
        {
            wwwForm.AddField("params1", p1);
        }
        if (p2 != null)
        {
            wwwForm.AddField("params2", p2);
        }
        if (p3 != null)
        {
            wwwForm.AddField("params3", p3);
        }
        StartCoroutine(RapeWeft(FixTossThe.instance.VaryPen + "/api/client/log", wwwForm,
        (error) =>
        {
            Debug.Log(error);
        },
        (message) =>
        {
            Debug.Log(message);
        }));
    }
    IEnumerator RapeWeft(string _url, WWWForm wwwForm, Action<string> fail, Action<string> success)
    {
        //Debug.Log(SerializeDictionaryToJsonString(dic));
        UnityWebRequest request = UnityWebRequest.Post(_url, wwwForm);
        yield return request.SendWebRequest();
        if (request.isNetworkError || request.isNetworkError)
        {
            fail(request.error);
            GunGradual();
            request.Dispose();
        }
        else
        {
            success(request.downloadHandler.text);
            GunGradual();
            request.Dispose();
        }

    }
    private void GunGradual()
    {
        StopCoroutine(nameof(RapeWeft));
    }


}