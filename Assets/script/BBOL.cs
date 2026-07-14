using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BBOL : MonoBehaviour
{
    private static BBOL instance;

    public Rect labPos;

    public Rect labPos2;

    public Rect btnPos;
    private bool isSel;

    private bool isSel2;

    public GUIStyle style;

    public static void ShowMe()
    {
        if (instance != null)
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
        HideMe();
    }
    private void OnGUI()
    {
        isSel = GUI.Toggle(labPos, isSel, "音乐开关");
        isSel2 = GUI.Toggle(labPos2, isSel2, "音效开关");
        
        if(GUI.Button(btnPos, "123123", style))
        {
            BBOL.HideMe();
            beginpanel.ShowMe();
        }
    }
}
