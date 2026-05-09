using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MySceneManager : MonoBehaviour
{
    public string SceneToTitle;
    public string SceneToGame;
    public string SceneToLiving;
    public string SceneToBath;
    public string SceneToPlay;

    public void LoadTitle()
    {
        SceneManager.LoadScene(SceneToTitle);
    }

    public void LoadLiving()
    {
        SceneManager.LoadScene(SceneToLiving);
    }

    public void LoadBath()
    {
        SceneManager.LoadScene(SceneToBath);
    }

    public void LoadPlay()
    {
        SceneManager.LoadScene(SceneToPlay);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
