using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntimacyShopManager : MonoBehaviour
{
    public GameObject IntimacyShopPanel;
    public GameObject NotEnoughPanel;

    public void OpenIntimacyShopPanel()
    {
        IntimacyShopPanel.SetActive(true);
    }

    public void CloseIntimacyShopPanel()
    {
        IntimacyShopPanel.SetActive(false);
    }

    public void CloseNotEnoughPanel()
    {
        NotEnoughPanel.SetActive(false);
    }

    public void BuySnack()
    {
        if (PlayerPrefs.GetInt("myCoin", 0) < 3000)
        {
            NotEnoughPanel.SetActive(true);
        }
        else
        {
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) - 3000);
            PlayerPrefs.SetInt("SnackNum", PlayerPrefs.GetInt("SnackNum", 0) + 1);
        }
    }

    public void BuySpecialFood()
    {
        if (PlayerPrefs.GetInt("myCoin", 0) < 25000)
        {
            NotEnoughPanel.SetActive(true);
        }
        else
        {
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) - 25000);
            PlayerPrefs.SetInt("SpecialFoodNum", PlayerPrefs.GetInt("SpecialFoodNum", 0) + 1);
        }
    }

    public void BuyWalk()
    {
        if (PlayerPrefs.GetInt("myCoin", 0) < 200000)
        {
            NotEnoughPanel.SetActive(true);
        }
        else
        {
            PlayerPrefs.SetInt("myCoin", PlayerPrefs.GetInt("myCoin", 0) - 200000);
            PlayerPrefs.SetInt("WalkNum", PlayerPrefs.GetInt("WalkNum", 0) + 1);
        }
    }
}
