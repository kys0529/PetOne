using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetAnimManager : MonoBehaviour
{
    public Animator anim;

    void Awake()
    {
        anim = gameObject.GetComponent<Animator>();

        if (PlayerPrefs.GetInt("IsChange", 0) == 1)
            SetCatImage();
    }

    public void SetDogImage()
    {
        anim.SetBool("IsChange", false);
        PlayerPrefs.SetInt("IsChange", 0);
    }

    public void SetCatImage()
    {
        anim.SetBool("IsChange", true);
        PlayerPrefs.SetInt("IsChange", 1);
    }
}
