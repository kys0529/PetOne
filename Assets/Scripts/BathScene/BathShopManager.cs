using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BathShopManager : MonoBehaviour
{
    BathSpriteManager BSM;

    public GameObject ShopPanel;
    public GameObject NotEnoughPanel;
    public int MyCoin;
    public Button BathUpButton;
    public Text BathUpText;
    public Text NowBathLv;
    public Text BathUpCost;

    int[] CostByLv  = new int[3];

    void Awake()
    {
        BSM = GameObject.Find("BathSpriteManager").GetComponent<BathSpriteManager>();

        CostByLv[0] = 5000;
        CostByLv[1] = 150000;
        CostByLv[2] = 3000000;
    }

    void Update()
    {   if(PlayerPrefs.GetInt("myBathLv", 0) == 3)
        {
            NowBathLv.text = "현재 Bath Room Lv : " + PlayerPrefs.GetInt("myBathLv", 0);
            BathUpText.text = "업그레이드 최대치";
            BathUpCost.text = "구매 불가";
        }
        else
        {
            NowBathLv.text = "현재 Bath Room Lv : " + PlayerPrefs.GetInt("myBathLv", 0);
            BathUpCost.text = "" + CostByLv[PlayerPrefs.GetInt("myBathLv", 0)];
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

    public void UpgradeBath()
    {
        if (PlayerPrefs.GetInt("myBathLv", 0) == 3)
        {
            return;
        }

        if (PlayerPrefs.GetInt("myCoin", 0) < CostByLv[PlayerPrefs.GetInt("myBathLv", 0)])
        {
            NotEnoughPanel.SetActive(true);
        }
        else
        {
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) - CostByLv[PlayerPrefs.GetInt("myBathLv", 0)]);
            PlayerPrefs.SetInt("myBathLv", PlayerPrefs.GetInt("myBathLv", 0) + 1);
            BSM.ChangeBathImg();
        }
    }
}