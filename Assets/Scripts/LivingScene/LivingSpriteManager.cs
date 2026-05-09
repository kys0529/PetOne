using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LivingSpriteManager : MonoBehaviour
{
    public SpriteRenderer ClockSpriteR;
    public Sprite Level1_Clock;
    public Sprite Level2_Clock;
    public Sprite Level3_Clock;

    public SpriteRenderer FoodSpriteR;
    public Sprite Level1_Food;
    public Sprite Level2_Food;

    public SpriteRenderer ObjectSpriteR;
    public Sprite Level1_Object;
    public Sprite Level2_Object;
    public Sprite Level3_Object;

    public SpriteRenderer RugSpriteR;
    public Sprite Level1_Rug;
    public Sprite Level2_Rug;

    public SpriteRenderer WindowSpriteR;
    public Sprite Level1_Window;
    public Sprite Level2_Window;
    public Sprite Level3_Window;

    public SpriteRenderer WallSpriteR;
    public Sprite Level1_Wall;
    public Sprite Level2_Wall;

    public SpriteRenderer FloorSpriteR;
    public Sprite Level1_Floor;
    public Sprite Level2_Floor;

    void Awake()
    {
        ChangeLivingImg();

        SpriteRenderer ClockSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer FoodSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer ObjectSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer RugSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer WindowSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer WallSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer FloorSpriteR = gameObject.GetComponent<SpriteRenderer>();
    }

    public void ChangeLivingImg()
    {
        if (PlayerPrefs.GetInt("myLivingLv", 0) == 1)
        {
            ClockSpriteR.sprite = Level1_Clock;
            FoodSpriteR.sprite = Level1_Food;
            ObjectSpriteR.sprite = Level1_Object;
            RugSpriteR.sprite = Level1_Rug;
            WindowSpriteR.sprite = Level1_Window;
            WallSpriteR.sprite = Level1_Wall;
            FloorSpriteR.sprite = Level1_Floor;
        }
        else if (PlayerPrefs.GetInt("myLivingLv", 0) == 2)
        {
            ClockSpriteR.sprite = Level2_Clock;
            FoodSpriteR.sprite = Level1_Food;
            ObjectSpriteR.sprite = Level2_Object;
            RugSpriteR.sprite = Level1_Rug;
            WindowSpriteR.sprite = Level2_Window;
            WallSpriteR.sprite = Level1_Wall;
            FloorSpriteR.sprite = Level1_Floor;
        }
        else if (PlayerPrefs.GetInt("myLivingLv", 0) == 3)
        {
            ClockSpriteR.sprite = Level3_Clock;
            FoodSpriteR.sprite = Level2_Food;
            ObjectSpriteR.sprite = Level3_Object;
            RugSpriteR.sprite = Level2_Rug;
            WindowSpriteR.sprite = Level3_Window;
            WallSpriteR.sprite = Level2_Wall;
            FloorSpriteR.sprite = Level2_Floor;
        }
    }
}
