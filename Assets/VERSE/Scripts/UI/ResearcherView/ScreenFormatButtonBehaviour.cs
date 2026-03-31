using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScreenFormatButtonBehaviour : MonoBehaviour
{
    [field: SerializeField]
    private GameObject ScreenPanel { get; set; }

    [field: SerializeField]
    public bool IsActive { get; set; }

    [field: SerializeField]
    private ScreenFormatButtonBehaviour[] OtherScreenFormatButtons { get; set; }

    private Image ButtonImage { get; set; }

    private Image ButtonIconImage { get; set; }


    private void Start()
    {
        ButtonImage = GetComponent<Image>();
        ButtonIconImage = transform.GetChild(0).GetComponent<Image>();

        if (!IsActive) 
        {
            DisableScreen();
        }
    }

    private void DisableOtherScreens() 
    { 
        foreach(var buttons in OtherScreenFormatButtons) 
        {
            buttons.DisableScreen();
        }
    }

    public void EnableScreen() 
    {
        IsActive = true;
        ScreenPanel.SetActive(true);
        ChangeButtonAlpha();
        DisableOtherScreens();
    }

    private void DisableScreen()
    {
        IsActive = false;
        ScreenPanel.SetActive(false);
        ChangeButtonAlpha();
    }


    private void ChangeButtonAlpha() 
    {
        if (IsActive)
        {
            ButtonImage.color = new Color(56f / 255f, 128f / 255f, 194f / 255f, 1f);
            ButtonIconImage.color = new Color(0f, 0f, 0f, 1f);
        }
        else
        {
            ButtonImage.color = new Color(56f / 255f, 128f / 255f, 194f / 255f, 0.75f);
            ButtonIconImage.color = new Color(0f, 0f, 0f, 0.75f);
        }
    }
}
