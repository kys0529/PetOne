using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ForProfessor : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    CoinManager CM;

    void Awake()
    {
        CM = GameObject.Find("CoinManager").GetComponent<CoinManager>();
    }

    public void OnPointerDown(PointerEventData data)
    {
        PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) + 500000);
    }

    public void OnPointerUp(PointerEventData data)
    {

    }
}
