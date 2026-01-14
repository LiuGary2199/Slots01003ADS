using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WishSecrecy : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("time")]    public float Cord= 1;
    void Start()
    {
        Invoke(nameof(Secrecy), Cord);
    }
    void Secrecy()
    {
        Destroy(gameObject);
    }

}
