using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider slider;

    void Awake()
    {
        float InitialVolume = PlayerPrefs.GetFloat("myVolume");
        slider.value = InitialVolume;
    }

    public void SetVolume(float sliderValue)
    {
        float Volume = slider.value;
        mixer.SetFloat("BGMVolume", Volume);
        PlayerPrefs.SetFloat("myVolume", Volume);
    }
}
