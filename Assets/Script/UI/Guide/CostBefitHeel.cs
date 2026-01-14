using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// ���������ο�
/// </summary>
public class CostBefitHeel : MonoBehaviour
{
    public static CostBefitHeel instance;
[UnityEngine.Serialization.FormerlySerializedAs("Hand")]    public GameObject Know;
[UnityEngine.Serialization.FormerlySerializedAs("TextBg")]    public GameObject FirmOx;
[UnityEngine.Serialization.FormerlySerializedAs("target")]
    /// <summary>
    /// ������ʾĿ��
    /// </summary>
    public GameObject Sprout;
[UnityEngine.Serialization.FormerlySerializedAs("Text")]
    public Text Firm;
    /// <summary>
    /// ����Χ����
    /// </summary>
    private Vector3[] Wealthy= new Vector3[4];
    /// <summary>
    /// �ο���������
    /// </summary>
    private Vector4 Permit;
    /// <summary>
    /// ���յ�ƫ��x
    /// </summary>
    private float SproutFamineX= 0;
    /// <summary>
    /// ���յ�ƫ��y
    /// </summary>
    private float SproutFamineY= 0;
    /// <summary>
    /// ���ֲ���
    /// </summary>
    private Material Narcotic;
    /// <summary>
    /// ��ǰ��ƫ��x
    /// </summary>
    private float CranialFamineX= 0f;
    /// <summary>
    /// ��ǰ��ƫ��y
    /// </summary>
    private float CranialFamineY= 0f;
    /// <summary>
    /// �����������ŵĶ���ʱ��
    /// </summary>
    private float CleverWish= 0.1f;
    /// <summary>
    /// �¼���͸���
    /// </summary>
    private FalconerSpineFantastic CruelFantastic;

    private void Awake()
    {
        instance = this;
    }
[UnityEngine.Serialization.FormerlySerializedAs("Currentindex")]
    public int Domestically;

    public void LowaBefit(GameObject _target, string text)
    {
        if (_target == null)
        {
            Know.SetActive(false);
            if (Narcotic == null)
            {
                Narcotic = GetComponent<Image>().material;
            }
            Narcotic.SetVector("_Center", new Vector4(0, 0, 0, 0));
            Narcotic.SetFloat("_SliderX", 0);
            Narcotic.SetFloat("_SliderY", 0);
            // ���û��target�������������ر�����
            GetComponent<Button>().onClick.AddListener(() =>
            {
                //UserGuideManager.instance.FinishUserGuide();
            });
        }
        else
        {
            DOTween.Kill("NewUserHandAnimation");
            Clip(_target);
            GetComponent<Button>().onClick.RemoveAllListeners();
        }

        if (!string.IsNullOrEmpty(text))
        {
            Firm.text = text;

            Firm.transform.parent.gameObject.SetActive(true);
            var pos = Know.transform.localPosition;
            //TextBg.transform.localPosition = new Vector3(pos.x, pos.y + 400, 0);
        }
        else
        {
            Firm.transform.parent.gameObject.SetActive(false);
        }
    }


    public void Clip(GameObject _target)
    {
        this.Sprout = _target;

        CruelFantastic = GetComponent<FalconerSpineFantastic>();
        if (CruelFantastic != null)
        {
            CruelFantastic.YewLimnerQuick(_target.GetComponent<Image>());
        }

        Canvas canvas = UIChapel.VasCerebral().HookStrive.GetComponent<Canvas>();

        //��ȡ����������ĸ��������������
        if (Sprout.GetComponent<RectTransform>() != null)
        {
            Sprout.GetComponent<RectTransform>().GetWorldCorners(Wealthy);
        }
        else
        {
            Vector3 pos = Camera.main.WorldToScreenPoint(_target.transform.position);
            pos = UIChapel.VasCerebral().UIHurtle.GetComponent<Camera>().ScreenToWorldPoint(pos);
            float width = 0.2f * 3;
            float height = 0.5f * 2;
            Wealthy[0] = new Vector3(pos.x - width, pos.y - height);
            Wealthy[1] = new Vector3(pos.x - width, pos.y + height);
            Wealthy[2] = new Vector3(pos.x + width, pos.y + height);
            Wealthy[3] = new Vector3(pos.x + width, pos.y - height);
        }
        //���������ʾ�����ڻ����еķ�Χ
        SproutFamineX = Vector2.Distance(GroomMyStriveMob(canvas, Wealthy[0]), GroomMyStriveMob(canvas, Wealthy[3])) / 2f;
        SproutFamineY = Vector2.Distance(GroomMyStriveMob(canvas, Wealthy[0]), GroomMyStriveMob(canvas, Wealthy[1])) / 2f;
        //���������ʾ���������
        float x = Wealthy[0].x + ((Wealthy[3].x - Wealthy[0].x) / 2);
        float y = Wealthy[0].y + ((Wealthy[1].y - Wealthy[0].y) / 2);
        Vector3 centerWorld = new Vector3(x, y, 0);
        Vector2 Permit= GroomMyStriveMob(canvas, centerWorld);
        //�������ֲ����е����ı���
        Vector4 centerMat = new Vector4(Permit.x, Permit.y, 0, 0);
        Narcotic = GetComponent<Image>().material;
        Narcotic.SetVector("_Center", centerMat);
        //���㵱ǰ������ʾ����İ뾶
        RectTransform canRectTransform = canvas.transform as RectTransform;
        if (canRectTransform != null)
        {
            //��ȡ����������ĸ�����
            canRectTransform.GetWorldCorners(Wealthy);
            //����ƫ�Ƴ�ʼֵ
            for (int i = 0; i < Wealthy.Length; i++)
            {
                if (i % 2 == 0)
                {
                    CranialFamineX = Mathf.Max(Vector3.Distance(GroomMyStriveMob(canvas, Wealthy[i]), Permit), CranialFamineX);
                }
                else
                {
                    CranialFamineY = Mathf.Max(Vector3.Distance(GroomMyStriveMob(canvas, Wealthy[i]), Permit), CranialFamineY);
                }
            }
        }
        //�������ֲ����е�ǰƫ�Ƶı���
        Narcotic.SetFloat("_SliderX", CranialFamineX);
        Narcotic.SetFloat("_SliderY", CranialFamineY);
        Know.transform.localScale = new Vector3(1, 1, 1);
        StartCoroutine(LowaKnow(Permit));
    }

    private IEnumerator LowaKnow(Vector2 center)
    {
        Know.SetActive(false);
        yield return new WaitForSeconds(CleverWish);

        Know.transform.localPosition = new Vector2(center.x, center.y -50);
        PageKnowSandstone();
        //Hand.SetActive(true);
    }
    /// <summary>
    /// �����ٶ�
    /// </summary>
    private float CleverAccustomX= 0f;
    private float CleverAccustomY= 0f;
    private void Update()
    {
        if (Narcotic == null || Sprout == null) return;

        CranialFamineX = SproutFamineX;
        Narcotic.SetFloat("_SliderX", CranialFamineX);
        CranialFamineY = SproutFamineY;
        Narcotic.SetFloat("_SliderY", CranialFamineY);


        /* //�ӵ�ǰƫ������Ŀ��ƫ������ֵ��ʾ��������
         float valueX = Mathf.SmoothDamp(currentOffsetX, targetOffsetX, ref shrinkVelocityX, shrinkTime);
         float valueY = Mathf.SmoothDamp(currentOffsetY, targetOffsetY, ref shrinkVelocityY, shrinkTime);
         if (!Mathf.Approximately(valueX, currentOffsetX))
         {
             currentOffsetX = valueX;
             material.SetFloat("_SliderX", currentOffsetX);
         }
         if (!Mathf.Approximately(valueY, currentOffsetY))
         {
             currentOffsetY = valueY;
             material.SetFloat("_SliderY", currentOffsetY);
         }*/


    }

    /// <summary>
    /// ��������ת��Ϊ��������
    /// </summary>
    /// <param name="canvas">����</param>
    /// <param name="world">��������</param>
    /// <returns></returns>
    private Vector2 GroomMyStriveMob(Canvas canvas, Vector3 world)
    {
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, world, canvas.GetComponent<Camera>(), out position);
        return position;
    }

    public void PageKnowSandstone()
    {

        var s = DOTween.Sequence();
        s.Append(Know.transform.DOLocalMoveY(Know.transform.localPosition.y + 10f, 0.5f));
        s.Append(Know.transform.DOLocalMoveY(Know.transform.localPosition.y, 0.5f));
        //s.Join(Hand.transform.DOScaleY(1.1f, 0.02f));
        //s.Join(Hand.transform.DOScaleX(0.9f, 0.02f).OnComplete(() =>
        //{
        //    Hand.transform.DOScaleY(0.9f, 0.02f);
        //    Hand.transform.DOScaleX(1.1f, 0.02f).OnComplete(() =>
        //    {
        //        Hand.transform.DOScale(1f, 0.02f);
        //    });
        //}));
        s.SetLoops(-1);
        s.SetId("NewUserHandAnimation");
    }

    public void OnDisable()
    {
        DOTween.Kill("NewUserHandAnimation");
    }
}
