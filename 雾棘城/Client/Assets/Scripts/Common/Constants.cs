using UnityEngine;
public enum TxtColor {
    Red,
    Green,
    Blue,
    Yellow
}

public enum DamageType {
    None,
    AD = 1,
    AP = 2
}

public enum EntityType {
    None,
    Player,
    Monster
}

public enum EntityState {
    None,
    BatiState,
}

public enum MonsterType {
    None,
    Normal = 1,
    Boss = 2
}


public class Constants {
    private const string ColorRed = "<color=#FF0000FF>";
    private const string ColorGreen = "<color=#00FF00FF>";
    private const string ColorBlue = "<color=#00B4FFFF>";
    private const string ColorYellow = "<color=#FFFF00FF>";
    private const string ColorEnd = "</color>";

    public static string Color(string str, TxtColor c) {
        string result = "";
        switch (c) {
            case TxtColor.Red:
                result = ColorRed + str + ColorEnd;
                break;
            case TxtColor.Green:
                result = ColorGreen + str + ColorEnd;
                break;
            case TxtColor.Blue:
                result = ColorBlue + str + ColorEnd;
                break;
            case TxtColor.Yellow:
                result = ColorYellow + str + ColorEnd;
                break;
        }
        return result;
    }

    public const int NPCWiseMan = 0;
    public const int NPCGeneral = 1;
    public const int NPCArtisan = 2;
    public const int NPCTrader = 3;


    public const string SceneLogin = "SceneLogin";
    public const int MainCityMapID = 10000;


    public const string BGLogin = "bgLogin";
    public const string BGMainCity = "bgMainCity";
    public const string BGHuangYe = "bgHuangYe";
    public const string AssassinHit = "assassin_Hit";


    public const string UILoginBtn = "uiLoginBtn";

    public const string UIClickBtn = "uiClickBtn";
    public const string UIExtenBtn = "uiExtenBtn";
    public const string UIOpenPage = "uiOpenPage";
    public const string FBItemEnter = "fbitem";

    public const string FBLose = "fblose";
    public const string FBLogoEnter = "fbwin";




    public const int ScreenStandardWidth = 1334;
    public const int ScreenStandardHeight = 750;
    public const int ScreenOPDis = 90;

    public const int ActionDefault = -1;
    public const int ActionBorn = 0;
    public const int ActionDie = 100;
    public const int ActionHit = 101;


    public const int DieAniLength = 5000;


    public const int BlendIdle = 0;
    public const int BlendMove = 1;

    public const int PlayerMoveSpeed = 8;
    public const int MonsterMoveSpeed = 3;

    public const float AccelerSpeed = 5;
    public static float AccelerHPSpeed = 0.3F;

    public static int ComboSpace = 500;

}