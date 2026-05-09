using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionManager : MonoBehaviour
{
    public GameObject OptionPanel;
    public GameObject QuestionPanel;
    public GameObject BGMManager;

    void Awake()
    {
        BGMManager = GameObject.Find("BGMManager");
    }

    public void OpenOptionPanel()
    {
        OptionPanel.SetActive(true);
    }

    public void CloseOptionPanel()
    {
        OptionPanel.SetActive(false);
    }

    public void OpenQuestionPanel()
    {
        QuestionPanel.SetActive(true);
    }

    public void CloseQuestionPanel()
    {
        QuestionPanel.SetActive(false);
    }

    public void StartBGMManager()
    {
        BGMManager.GetComponent<BGMManager>().StartBGM();
    }

    public void StopBGMManager()
    {
        BGMManager.GetComponent<BGMManager>().StopBGM();
    }
}
