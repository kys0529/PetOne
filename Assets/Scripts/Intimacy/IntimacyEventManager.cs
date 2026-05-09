using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IntimacyEventManager : MonoBehaviour
{
    public int[] AchievementLevel;
    public string[] DogEventString;
    public string[] CatEventString;

    public GameObject AchievementPopUp, AchivementPanel, AchivementStoryPanel;
    public GameObject DogIntimacyLevel5, DogIntimacyLevel10, DogIntimacyLevel30;
    public GameObject CatIntimacyLevel5, CatIntimacyLevel10, CatIntimacyLevel30;

    public Sprite DogAngryFace, DogIdleFace, DogHappyFace;
    public Sprite CatAngryFace, CatIdleFace, CatHappyFace;

    public Text EventText;
    public GameObject EventImage;
    public Sprite DogLevel5EventImage, DogLevel10EventImage, DogLevel30EventImage;
    public Sprite CatLevel5EventImage, CatLevel10EventImage, CatLevel30EventImage;

    void Awake() 
    {
        AchievementLevel = new int[] {5, 10, 30};
        DogEventString = new string[] {"오늘은 주인이 일찍 왔다! 많이 기다렸는데 잠들기 전에 꼭 나랑 놀아줘라!", "내가 제일 좋아하는 고구마.. 주인이 난 안 주고 혼자 먹는다..", "오늘 주인과 산책하면서 친구들을 많이 만났는데 내가 제일 소두다!"};
        CatEventString = new string[] {"하찮게 생긴 놈이 자꾸 귀찮게 한다. 내 눈 앞에서 사라졌으면 좋겠다. 모든게 귀찮다.", "주인놈이 이상한 막대기를 사왔다. 요란하게 움직이는게 신경쓰인다. 잡아먹어야지.", "우와..! 너무 맛있다..! 이건 뭘까? 마약인가봐!"};
    }

    void Update()
    {
        IsReachAchieveLevel();
    }

    void IsReachAchieveLevel()
    {
        if ((PlayerPrefs.GetInt("myDogIntimacyLv", 1) >= AchievementLevel[0]) && PlayerPrefs.GetInt("IsChange", 0) == 0) // 옵션이 강아지일 경우
        {
            if ((PlayerPrefs.GetInt("myDogIntimacyLv", 1) >= AchievementLevel[1]) && PlayerPrefs.GetInt("IsChange", 0) == 0)
            {
                if ((PlayerPrefs.GetInt("myDogIntimacyLv", 1) >= AchievementLevel[2]) && PlayerPrefs.GetInt("IsChange", 0) == 0)
                {
                    if (PlayerPrefs.GetInt("AchieveDogLevel30Key", 0) == 0)
                    {
                        ShowAchievementText();
                        PlayerPrefs.SetInt("AchieveDogLevel30Key", 1);
                    }
                    DogIntimacyLevel30.GetComponent<Image>().sprite = DogHappyFace;
                }
                if (PlayerPrefs.GetInt("AchieveDogLevel10Key", 0) == 0)
                {
                    ShowAchievementText();
                    PlayerPrefs.SetInt("AchieveDogLevel10Key", 1);
                }
                DogIntimacyLevel10.GetComponent<Image>().sprite = DogIdleFace;
            }
            if (PlayerPrefs.GetInt("AchieveDogLevel5Key", 0) == 0)
            {
                ShowAchievementText();
                PlayerPrefs.SetInt("AchieveDogLevel5Key", 1);
            }
            DogIntimacyLevel5.GetComponent<Image>().sprite = DogAngryFace;
        }
        else if ((PlayerPrefs.GetInt("myCatIntimacyLv", 1) >= AchievementLevel[0]) && PlayerPrefs.GetInt("IsChange", 0) == 1) // 옵션이 고양이일 경우
        {
            if ((PlayerPrefs.GetInt("myCatIntimacyLv", 1) >= AchievementLevel[1]) && PlayerPrefs.GetInt("IsChange", 0) == 1)
            {
                if ((PlayerPrefs.GetInt("myCatIntimacyLv", 1) >= AchievementLevel[2]) && PlayerPrefs.GetInt("IsChange", 0) == 1)
                {
                    if (PlayerPrefs.GetInt("AchieveCatLevel30Key", 0) == 0)
                    {
                        ShowAchievementText();
                        PlayerPrefs.SetInt("AchieveCatLevel30Key", 1);
                    }
                    CatIntimacyLevel30.GetComponent<Image>().sprite = CatHappyFace;
                }
                if (PlayerPrefs.GetInt("AchieveCatLevel10Key", 0) == 0)
                {
                    ShowAchievementText();
                    PlayerPrefs.SetInt("AchieveCatLevel10Key", 1);
                }
                CatIntimacyLevel10.GetComponent<Image>().sprite = CatIdleFace;
            }
            if (PlayerPrefs.GetInt("AchieveCatLevel5Key", 0) == 0)
            {
                ShowAchievementText();
                PlayerPrefs.SetInt("AchieveCatLevel5Key", 1);
            }
            CatIntimacyLevel5.GetComponent<Image>().sprite = CatAngryFace;
        }
    }

    public void ClickDogLevel5()
    {
        if (PlayerPrefs.GetInt("AchieveDogLevel5Key", 0) == 1)
        {
            OpenAchievementStoryPanel(0, 0);
        }
    }

    public void ClickDogLevel10()
    {
        if (PlayerPrefs.GetInt("AchieveDogLevel10Key", 0) == 1)
        {
            OpenAchievementStoryPanel(0, 1);
        }
    }

    public void ClickDogLevel30()
    {
        if (PlayerPrefs.GetInt("AchieveDogLevel30Key", 0) == 1)
        {
            OpenAchievementStoryPanel(0, 2);
        }
    }

    public void ClickCatLevel5()
    {
        if (PlayerPrefs.GetInt("AchieveCatLevel5Key", 0) == 1)
        {
            OpenAchievementStoryPanel(1, 0);
        }
    }

    public void ClickCatLevel10()
    {
        if (PlayerPrefs.GetInt("AchieveCatLevel10Key", 0) == 1)
        {
            OpenAchievementStoryPanel(1, 1);
        }
    }

    public void ClickCatLevel30()
    {
        if (PlayerPrefs.GetInt("AchieveCatLevel30Key", 0) == 1)
        {
            OpenAchievementStoryPanel(1, 2);
        }
    }

    void ShowAchievementText()
    {
        AchievementPopUp.SetActive(true);
        Invoke("HideAchievementText", 2);
    }

    void HideAchievementText()
    {
        AchievementPopUp.SetActive(false);
    }

    public void OpenAchievementPanel()
    {
        AchivementPanel.SetActive(true);
    }

    public void CloseAchivementPanel()
    {
        AchivementPanel.SetActive(false);
    }

    public void OpenAchievementStoryPanel(int IsChange, int Order)
    {
        if(IsChange == 0) // 옵션이 강아지일 경우
        {
            if (Order == 0) // Level 5
            {
                EventImage.GetComponent<Image>().sprite = DogLevel5EventImage;
                EventText.text = DogEventString[Order];
                AchivementStoryPanel.SetActive(true);
            }
            else if (Order == 1) // Level 10
            {
                EventImage.GetComponent<Image>().sprite = DogLevel10EventImage;
                EventText.text = DogEventString[Order];
                AchivementStoryPanel.SetActive(true);
            }
            else if (Order == 2) // Level 30
            {
                EventImage.GetComponent<Image>().sprite = DogLevel30EventImage;
                EventText.text = DogEventString[Order];
                AchivementStoryPanel.SetActive(true);
            }
        }
        else // 옵션이 고양이일 경우
        {
            if (Order == 0) // Level 5
            {
                EventImage.GetComponent<Image>().sprite = CatLevel5EventImage;
                EventText.text = CatEventString[Order];
                AchivementStoryPanel.SetActive(true);
            }
            else if (Order == 1) // Level 10
            {
                EventImage.GetComponent<Image>().sprite = CatLevel10EventImage;
                EventText.text = CatEventString[Order];
                AchivementStoryPanel.SetActive(true);
            }
            else if (Order == 2) // Level 30
            {
                EventImage.GetComponent<Image>().sprite = CatLevel30EventImage;
                EventText.text = CatEventString[Order];
                AchivementStoryPanel.SetActive(true);
            }
        }
    }

    public void CloseAchievementStoryPanel()
    {
        AchivementStoryPanel.SetActive(false);
    }
}