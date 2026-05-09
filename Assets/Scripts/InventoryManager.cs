using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public GameObject InventoryPanel;
    public GameObject NotEnoughPanel;
    public GameObject LevelUpPanel;
    public GameObject PopUpPanel;
    public Text SnackNum;
    public Text SpecialFoodNum;
    public Text WalkNum;
    public Text BeforeLevelText;
    public Text AfterLevelText;
    public Image EatDogImage;
    public Image EatCatImage;
    public Image HappyDogImage;
    public Image HappyCatImage;
    public Image WalkDogImage;
    public Image WalkCatImage;
    int BeforeLevel;
    int AfterLevel;
    int IsWalk = 0;

    void Update()
    {
        SnackNum.text = "보유 : " + PlayerPrefs.GetInt("SnackNum", 0);
        SpecialFoodNum.text = "보유 : " + PlayerPrefs.GetInt("SpecialFoodNum", 0);
        WalkNum.text = "보유 : " + PlayerPrefs.GetInt("WalkNum", 0);
    }

    public void OpenInventoryPanel()
    {
        InventoryPanel.SetActive(true);
    }

    public void CloseInventoryPanel()
    {
        InventoryPanel.SetActive(false);
    }

    public void CloseNotEnoughPanel()
    {
        NotEnoughPanel.SetActive(false);
    }

    public void UseSnack()
    {
        if (PlayerPrefs.GetInt("SnackNum", 0) == 0)
        {
            NotEnoughPanel.SetActive(true);
        }
        else
        {
            if(PlayerPrefs.GetInt("IsChange", 0) == 0) // 옵션이 강아지일 경우
            {
                OpenPopUpPanel();
                PlayerPrefs.SetInt("SnackNum", PlayerPrefs.GetInt("SnackNum", 0) - 1);
                PlayerPrefs.SetFloat("NowDogIntimacyBar", PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) + 5);
                if (PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) >= PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10)
                {
                    BeforeLevel = PlayerPrefs.GetInt("myDogIntimacyLv", 1);
                    while (true)
                    {
                        if (PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) < PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10)
                            break;
                        PlayerPrefs.SetFloat("NowDogIntimacyBar", PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) - PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10);
                        PlayerPrefs.SetInt("myDogIntimacyLv", PlayerPrefs.GetInt("myDogIntimacyLv", 1) + 1);
                    }
                    AfterLevel = PlayerPrefs.GetInt("myDogIntimacyLv", 1);
                    BeforeLevelText.text = "" + BeforeLevel;
                    AfterLevelText.text = "" + AfterLevel;
                    OpenLevelUpPanel();
                }
            }
            else // 옵션이 고양이일 경우
            {
                OpenPopUpPanel();
                PlayerPrefs.SetInt("SnackNum", PlayerPrefs.GetInt("SnackNum", 0) - 1);
                PlayerPrefs.SetFloat("NowCatIntimacyBar", PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) + 5);
                if (PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) >= PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10)
                {
                    BeforeLevel = PlayerPrefs.GetInt("myCatIntimacyLv", 1);
                    while (true)
                    {
                        if (PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) < PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10)
                            break;
                        PlayerPrefs.SetFloat("NowCatIntimacyBar", PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) - PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10);
                        PlayerPrefs.SetInt("myCatIntimacyLv", PlayerPrefs.GetInt("myCatIntimacyLv", 1) + 1);
                    }
                    AfterLevel = PlayerPrefs.GetInt("myCatIntimacyLv", 1);
                    BeforeLevelText.text = "" + BeforeLevel;
                    AfterLevelText.text = "" + AfterLevel;
                    OpenLevelUpPanel();
                }
            }
        }
    }

    public void UseSpecialFood()
    {
        if (PlayerPrefs.GetInt("SpecialFoodNum", 0) == 0)
        {
            NotEnoughPanel.SetActive(true);
        }
        else
        {
            if (PlayerPrefs.GetInt("IsChange", 0) == 0) // 옵션이 강아지일 경우
            {
                OpenPopUpPanel();
                PlayerPrefs.SetInt("SpecialFoodNum", PlayerPrefs.GetInt("SpecialFoodNum", 0) - 1);
                PlayerPrefs.SetFloat("NowDogIntimacyBar", PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) + 50);
                if (PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) >= PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10)
                {
                    BeforeLevel = PlayerPrefs.GetInt("myDogIntimacyLv", 1);
                    while (true)
                    {
                        if (PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) < PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10)
                            break;
                        PlayerPrefs.SetFloat("NowDogIntimacyBar", PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) - PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10);
                        PlayerPrefs.SetInt("myDogIntimacyLv", PlayerPrefs.GetInt("myDogIntimacyLv", 1) + 1);
                    }
                    AfterLevel = PlayerPrefs.GetInt("myDogIntimacyLv", 1);
                    BeforeLevelText.text = "" + BeforeLevel;
                    AfterLevelText.text = "" + AfterLevel;
                    OpenLevelUpPanel();
                }
            }
            else // 옵션이 고양이일 경우
            {
                OpenPopUpPanel();
                PlayerPrefs.SetInt("SpecialFoodNum", PlayerPrefs.GetInt("SpecialFoodNum", 0) - 1);
                PlayerPrefs.SetFloat("NowCatIntimacyBar", PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) + 50);
                if (PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) >= PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10)
                {
                    BeforeLevel = PlayerPrefs.GetInt("myCatIntimacyLv", 1);
                    while (true)
                    {
                        if (PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) < PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10)
                            break;
                        PlayerPrefs.SetFloat("NowCatIntimacyBar", PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) - PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10);
                        PlayerPrefs.SetInt("myCatIntimacyLv", PlayerPrefs.GetInt("myCatIntimacyLv", 1) + 1);
                    }
                    AfterLevel = PlayerPrefs.GetInt("myCatIntimacyLv", 1);
                    BeforeLevelText.text = "" + BeforeLevel;
                    AfterLevelText.text = "" + AfterLevel;
                    OpenLevelUpPanel();
                }
            }
        }
    }

    public void UseWalk()
    {
        if (PlayerPrefs.GetInt("WalkNum", 0) == 0)
        {
            NotEnoughPanel.SetActive(true);
        }
        else
        {
            if (PlayerPrefs.GetInt("IsChange", 0) == 0) // 옵션이 강아지일 경우
            {
                IsWalk = 1;
                OpenPopUpPanel();
                PlayerPrefs.SetInt("WalkNum", PlayerPrefs.GetInt("WalkNum", 0) - 1);
                PlayerPrefs.SetFloat("NowDogIntimacyBar", PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) + 500);
                if (PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) >= PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10)
                {
                    BeforeLevel = PlayerPrefs.GetInt("myDogIntimacyLv", 1);
                    while (true)
                    {
                        if (PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) < PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10)
                            break;
                        PlayerPrefs.SetFloat("NowDogIntimacyBar", PlayerPrefs.GetFloat("NowDogIntimacyBar", 0f) - PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10);
                        PlayerPrefs.SetInt("myDogIntimacyLv", PlayerPrefs.GetInt("myDogIntimacyLv", 1) + 1);
                    }
                    AfterLevel = PlayerPrefs.GetInt("myDogIntimacyLv", 1);
                    BeforeLevelText.text = "" + BeforeLevel;
                    AfterLevelText.text = "" + AfterLevel;
                    OpenLevelUpPanel();
                }
            }
            else // 옵션이 고양이일 경우
            {
                IsWalk = 1;
                OpenPopUpPanel();
                PlayerPrefs.SetInt("WalkNum", PlayerPrefs.GetInt("WalkNum", 0) - 1);
                PlayerPrefs.SetFloat("NowCatIntimacyBar", PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) + 500);
                if (PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) >= PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10)
                {
                    BeforeLevel = PlayerPrefs.GetInt("myCatIntimacyLv", 1);
                    while (true)
                    {
                        if (PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) < PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10)
                            break;
                        PlayerPrefs.SetFloat("NowCatIntimacyBar", PlayerPrefs.GetFloat("NowCatIntimacyBar", 0f) - PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10);
                        PlayerPrefs.SetInt("myCatIntimacyLv", PlayerPrefs.GetInt("myCatIntimacyLv", 1) + 1);
                    }
                    AfterLevel = PlayerPrefs.GetInt("myCatIntimacyLv", 1);
                    BeforeLevelText.text = "" + BeforeLevel;
                    AfterLevelText.text = "" + AfterLevel;
                    OpenLevelUpPanel();
                }
            }
        }
    }

    public void OpenLevelUpPanel()
    {
        LevelUpPanel.SetActive(true);
    }

    public void CloseLevelUpPanel()
    {
        LevelUpPanel.SetActive(false);
    }

    public void OpenPopUpPanel()
    {
        if (PlayerPrefs.GetInt("IsChange", 0) == 1 && IsWalk == 0) // 옵션이 고양이일 경우
        {
            EatDogImage.enabled = false;
            EatCatImage.enabled = true;
            HappyDogImage.enabled = false;
            HappyCatImage.enabled = false;
            WalkDogImage.enabled = false;
            WalkCatImage.enabled = false;
        }
        else if (PlayerPrefs.GetInt("IsChange", 0) == 0 && IsWalk == 0) // 옵션이 강아지인 경우
        {
            EatDogImage.enabled = true;
            EatCatImage.enabled = false;
            HappyDogImage.enabled = false;
            HappyCatImage.enabled = false;
            WalkDogImage.enabled = false;
            WalkCatImage.enabled = false;
        }
        else if (PlayerPrefs.GetInt("IsChange", 0) == 1 && IsWalk == 1) // 옵션이 고양이면서 산책을 사용했을 경우
        {
            EatDogImage.enabled = false;
            EatCatImage.enabled = false;
            HappyDogImage.enabled = false;
            HappyCatImage.enabled = false;
            WalkDogImage.enabled = false;
            WalkCatImage.enabled = true;
        }
        else if (PlayerPrefs.GetInt("IsChange", 0) == 0 && IsWalk == 1) // 옵션이 강아지면서 산책을 사용했을 경우
        {
            EatDogImage.enabled = false;
            EatCatImage.enabled = false;
            HappyDogImage.enabled = false;
            HappyCatImage.enabled = false;
            WalkDogImage.enabled = true;
            WalkCatImage.enabled = false;
        }
        PopUpPanel.SetActive(true);
        if (IsWalk == 0)
        {
            Invoke("ChangeHappy", 2);
            Invoke("ClosePopUpPanel", 4);
        }
        else
        {
            Invoke("ClosePopUpPanel", 2);
        }
    }

    public void ChangeHappy()
    {
        if (PlayerPrefs.GetInt("IsChange", 0) == 1 && IsWalk == 0) // 옵션이 고양이일 경우
        {
            EatDogImage.enabled = false;
            EatCatImage.enabled = false;
            HappyDogImage.enabled = false;
            HappyCatImage.enabled = true;
            WalkDogImage.enabled = false;
            WalkCatImage.enabled = false;
        }
        else if (PlayerPrefs.GetInt("IsChange", 0) == 0 && IsWalk == 0) // 옵션이 강아지인 경우
        {
            EatDogImage.enabled = false;
            EatCatImage.enabled = false;
            HappyDogImage.enabled = true;
            HappyCatImage.enabled = false;
            WalkDogImage.enabled = false;
            WalkCatImage.enabled = false;
        }
    }

    public void ClosePopUpPanel() {
        IsWalk = 0;
        PopUpPanel.SetActive(false); 
    }
}