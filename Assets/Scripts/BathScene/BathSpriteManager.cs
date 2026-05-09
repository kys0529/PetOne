using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BathSpriteManager : MonoBehaviour
{
    public SpriteRenderer WashSpriteR;
    public Sprite Level1_Wash;
    public Sprite Level2_Wash;
    public Sprite Level3_Wash;

    public SpriteRenderer MirrorSpriteR;
    public Sprite Level1_Mirror;
    public Sprite Level2_Mirror;
    public Sprite Level3_Mirror;

    public SpriteRenderer ShowerSpriteR;
    public Sprite Level1_Shower;
    public Sprite Level2_Shower;
    public Sprite Level3_Shower;

    public SpriteRenderer DryerSpriteR;
    public Sprite Level1_Dryer;
    public Sprite Level2_Dryer;
    public Sprite Level3_Dryer;

    public SpriteRenderer WallSpriteR;
    public Sprite Level1_Wall;

    public SpriteRenderer TileSpriteR;
    public Sprite Level1_Tile;

    void Awake()
    {
        ChangeBathImg();

        SpriteRenderer WashSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer MirrorSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer ShowerSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer DryerSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer WallSpriteR = gameObject.GetComponent<SpriteRenderer>();
        SpriteRenderer TileSpriteR = gameObject.GetComponent<SpriteRenderer>();
    }

    public void ChangeBathImg()
    {
        if (PlayerPrefs.GetInt("myBathLv", 0) == 1)
        {
            WashSpriteR.sprite = Level1_Wash;
            MirrorSpriteR.sprite = Level1_Mirror;
            ShowerSpriteR.sprite = Level1_Shower;
            DryerSpriteR.sprite = Level1_Dryer;
        }
        else if (PlayerPrefs.GetInt("myBathLv", 0) == 2)
        {
            WashSpriteR.sprite = Level2_Wash;
            MirrorSpriteR.sprite = Level2_Mirror;
            ShowerSpriteR.sprite = Level2_Shower;
            DryerSpriteR.sprite = Level2_Dryer;
            WallSpriteR.sprite = Level1_Wall;
            TileSpriteR.sprite = Level1_Tile;
        }
        else if (PlayerPrefs.GetInt("myBathLv", 0) == 3)
        {
            WashSpriteR.sprite = Level3_Wash;
            MirrorSpriteR.sprite = Level3_Mirror;
            ShowerSpriteR.sprite = Level3_Shower;
            DryerSpriteR.sprite = Level3_Dryer;
            WallSpriteR.sprite = Level1_Wall;
            TileSpriteR.sprite = Level1_Tile;
        }
    }
}
