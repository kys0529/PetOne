using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LivingShopManager : MonoBehaviour
{
    LivingSpriteManager LSM;

    public GameObject ShopPanel;
    public GameObject NotEnoughPanel;
    public int MyCoin;
    public Button LivingUpButton;
    public Text LivingUpText;
    public Text NowLivingLv;
    public Text LivingUpCost;

    int[] CostByLv = new int[3];

    void Awake()
    {
        LSM = GameObject.Find("LivingSpriteManager").GetComponent<LivingSpriteManager>();

        CostByLv[0] = 5000;
        CostByLv[1] = 150000;
        CostByLv[2] = 3000000;
    }

    void Update()
    {
        if (PlayerPrefs.GetInt("myLivingLv", 0) == 3)
        {
            NowLivingLv.text = "현재 Living Room Lv : " + PlayerPrefs.GetInt("myLivingLv", 0);
            LivingUpText.text = "업그레이드 최대치";
            LivingUpCost.text = "구매 불가";
        }
        else
        {
            NowLivingLv.text = "현재 Living Room Lv : " + PlayerPrefs.GetInt("myLivingLv", 0);
            LivingUpCost.text = "" + CostByLv[PlayerPrefs.GetInt("myLivingLv", 0)];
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

    public void UpgradeLiving()
    {
        if (PlayerPrefs.GetInt("myLivingLv", 0) == 3)
        {
            return;
        }

        if (PlayerPrefs.GetInt("myCoin", 0) < CostByLv[PlayerPrefs.GetInt("myLivingLv", 0)])
        {
            NotEnoughPanel.SetActive(true);
        }
        else
        {
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) - CostByLv[PlayerPrefs.GetInt("myLivingLv", 0)]);
            PlayerPrefs.SetInt("myLivingLv", PlayerPrefs.GetInt("myLivingLv", 0) + 1);
            LSM.ChangeLivingImg();
        }
    }
}
