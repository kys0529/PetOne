using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class BGMManager : MonoBehaviour
{
    GameObject BGM;
    AudioSource MySource;

    public AudioMixer mixer;

    void Awake()
    {
        BGM = GameObject.Find("BGMManager");
        MySource = BGM.GetComponent<AudioSource>();

        DontDestroyOnLoad(BGM);
    }

    public void StartBGM()
    {
        if (MySource.isPlaying)
            return;
        MySource.Play();
    }

    public void StopBGM()
    {
        MySource.Pause();
    }
}
