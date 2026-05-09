using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    public int MyCoin;
    public Text MyCoinUI;

    void Awake()
    {
        MyCoin = PlayerPrefs.GetInt("myCoin", 0);
        MyCoinUI.text = "" + MyCoin;
    }

    void Update()
    {
        MyCoinUI.text = "" + PlayerPrefs.GetInt("myCoin", 0);
    }
}