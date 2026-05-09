using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IntimacyManager : MonoBehaviour
{
    public Text NowIntimacyLv;
    public Text NowIntimacyBarText;
    public Text MaxIntimacyBarText;
    public Slider IntimacyBar;
    public float NowIntimacyBar;
    public float MaxIntimacyBar;

    void Awake()
    {
        if (PlayerPrefs.GetInt("IsChange", 0) == 0) // 옵션이 강아지인 경우
        {
            NowIntimacyBar = PlayerPrefs.GetFloat("NowDogIntimacyBar", 0);
            MaxIntimacyBar = PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10;
        }
        else // 옵션이 고양이인 경우
        {
            NowIntimacyBar = PlayerPrefs.GetFloat("NowCatIntimacyBar", 0);
            MaxIntimacyBar = PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10;
        }

        IntimacyBar.value = (float)NowIntimacyBar / (float)MaxIntimacyBar;

        if (PlayerPrefs.GetInt("IsChange", 0) == 0) // 옵션이 강아지인 경우
        {
            NowIntimacyLv.text = "" + PlayerPrefs.GetInt("myDogIntimacyLv", 1);
            NowIntimacyBarText.text = "" + PlayerPrefs.GetFloat("NowDogIntimacyBar", 0);
            MaxIntimacyBarText.text = "" + PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10;
        }
        else // 옵션이 고양이인 경우
        {
            NowIntimacyLv.text = "" + PlayerPrefs.GetInt("myCatIntimacyLv", 1);
            NowIntimacyBarText.text = "" + PlayerPrefs.GetFloat("NowCatIntimacyBar", 0);
            MaxIntimacyBarText.text = "" + PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10;
        }
    }

    void Update()
    {
        if (PlayerPrefs.GetInt("IsChange", 0) == 0) // 옵션이 강아지인 경우
        {
            NowIntimacyBar = PlayerPrefs.GetFloat("NowDogIntimacyBar", 0);
            MaxIntimacyBar = PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10;

            IntimacyBar.value = (float)NowIntimacyBar / (float)MaxIntimacyBar;

            NowIntimacyLv.text = "" + PlayerPrefs.GetInt("myDogIntimacyLv", 1);
            NowIntimacyBarText.text = "" + PlayerPrefs.GetFloat("NowDogIntimacyBar", 0);
            MaxIntimacyBarText.text = "" + PlayerPrefs.GetInt("myDogIntimacyLv", 1) * 10;
        }
        else // 옵션이 고양이인 경우
        {
            NowIntimacyBar = PlayerPrefs.GetFloat("NowCatIntimacyBar", 0);
            MaxIntimacyBar = PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10;

            IntimacyBar.value = (float)NowIntimacyBar / (float)MaxIntimacyBar;

            NowIntimacyLv.text = "" + PlayerPrefs.GetInt("myCatIntimacyLv", 1);
            NowIntimacyBarText.text = "" + PlayerPrefs.GetFloat("NowCatIntimacyBar", 0);
            MaxIntimacyBarText.text = "" + PlayerPrefs.GetInt("myCatIntimacyLv", 1) * 10;
        }
    }
}
