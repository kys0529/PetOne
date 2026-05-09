using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayShopManager : MonoBehaviour
{
    public GameObject ShopPanel;
    public GameObject NotEnoughPanel;
    public int MyCoin;
    public Text PlayUpText;
    public Text NowPlayLv;
    public Text PlayUpCost;

    int[] CostByLv = new int[5];

    void Awake()
    {
        CostByLv[0] = 200;
        CostByLv[1] = 3000;
        CostByLv[2] = 10000;
        CostByLv[3] = 600000;
        CostByLv[4] = 30000000;
    }

    void Update()
    {
        if (PlayerPrefs.GetInt("myPlayLv", 0) == 5)
        {
            NowPlayLv.text = "현재 Play Button Lv : " + PlayerPrefs.GetInt("myPlayLv", 0);
            PlayUpText.text = "업그레이드 최대치";
            PlayUpCost.text = "구매 불가";
        }
        else
        {
            NowPlayLv.text = "현재 Play Button Lv : " + PlayerPrefs.GetInt("myPlayLv", 0);
            PlayUpCost.text = "" + CostByLv[PlayerPrefs.GetInt("myPlayLv", 0)];
        }
    }

    public void OpenShopPanel()
    {
        ShopPanel.SetActive(true);
    }

    public void CloseShopPanel()
    {
        ShopPanel.SetActive(false);
    }

    public void CloseNotEnoughPanel()
    {
        NotEnoughPanel.SetActive(false);
    }

    public void UpgradePlay()
    {
        if(PlayerPrefs.GetInt("myPlayLv", 0) == 5)
        {
            return;
        }

        if (PlayerPrefs.GetInt("myCoin", 0) < CostByLv[PlayerPrefs.GetInt("myPlayLv", 0)])
        {
            NotEnoughPanel.SetActive(true);
        }
        else
        {
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) - CostByLv[PlayerPrefs.GetInt("myPlayLv", 0)]);
            PlayerPrefs.SetInt("myPlayLv", PlayerPrefs.GetInt("myPlayLv", 0) + 1);    
        }
    }
}
