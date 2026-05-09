using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TouchManager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    CoinManager CM;

    void Awake()
    {
        CM = GameObject.Find("CoinManager").GetComponent<CoinManager>();
    }

    public void OnPointerDown(PointerEventData data)
    {
        if (PlayerPrefs.GetInt("myPlayLv", 0) == 0)
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) + 1);
        else if (PlayerPrefs.GetInt("myPlayLv", 0) == 1)
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) + 5);
        else if (PlayerPrefs.GetInt("myPlayLv", 0) == 2)
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) + 30);
        else if (PlayerPrefs.GetInt("myPlayLv", 0) == 3)
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) + 150);
        else if (PlayerPrefs.GetInt("myPlayLv", 0) == 4)
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) + 500);
        else if (PlayerPrefs.GetInt("myPlayLv", 0) == 5)
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) + 500);
    }

    public void OnPointerUp(PointerEventData data)
    {

    }
}
