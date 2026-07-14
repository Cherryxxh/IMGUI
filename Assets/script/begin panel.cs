using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class beginpanel : MonoBehaviour
{
    private static beginpanel instance;
    public Rect labPos;

    public GUIContent labContent;

    public GUIStyle labStyle;

    public Rect btn1Pos;
    public Rect btn2Pos;
    public Rect btn3Pos;

    public GUIStyle btnStyle;

    public static void ShowMe()
    {
        if(instance != null)
        {
            instance.gameObject.SetActive(true);
        }
    }

    public static void HideMe()
    {
        if (instance != null)
        {
            instance.gameObject.SetActive(false);
        }
    }

    public void Awake()
    {
        instance = this;
    }
    private void OnGUI()
    {
        GUI.Label(labPos, labContent, labStyle);
        if(GUI.Button(btn1Pos, "开始游戏", btnStyle))
        {
            SceneManager.LoadScene("GameScene");
        }
        if(GUI.Button(btn2Pos, "设置", btnStyle))
        {
            beginpanel.HideMe();
            BBOL.ShowMe();
        }
        if(GUI.Button(btn3Pos, "退出游戏", btnStyle))
        {
            
        }
    }
}




