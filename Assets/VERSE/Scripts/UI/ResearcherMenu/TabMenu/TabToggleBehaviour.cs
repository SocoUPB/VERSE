using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class TabToggleBehaviour : MonoBehaviour
{
    [field: SerializeField]
    public TabMenuController TabMenuController { get; set; }

    [field: SerializeField]
    public int TabIndex { get; set; }

    [field: SerializeField]
    public GameObject Tab { get; set; }

    [field: SerializeField]
    private Image BackgroundImage { get; set; }

    [field: SerializeField]
    public TMP_Text Text { get; set; }

    [field: SerializeField]
    private Toggle Toggle { get; set; }

    public void SetMenuTabActive(bool active) 
    {
        if (active)
        {
            BackgroundImage.color = VERSE.Constants.UI_COLOR_BLUE;
            Text.color = Color.white;
        }
        else
        {
            BackgroundImage.color = VERSE.Constants.UI_COLOR_GREY;
            Text.color = Color.black;
        }

        Toggle.isOn = active;
        Tab.gameObject.SetActive(active);
        if (active) TabMenuController.ActiveTabIndex = TabIndex;
    }
}
