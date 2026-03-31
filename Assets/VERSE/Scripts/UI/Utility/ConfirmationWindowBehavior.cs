using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ConfirmationWindowBehavior : MonoBehaviour
{
    [field: SerializeField]
    private TMP_Text CustomText { get; set; }

    [field: SerializeField]
    private Button YesButton { get; set; }

    [field: SerializeField]
    private Button NoButton { get; set; }


    // Start is called before the first frame update
    void Start()
    {
        NoButton.onClick.AddListener(CloseWindow);
    }

    public void Init(string customWindowText, UnityAction YesButtonAction) 
    { 
        CustomText.text = customWindowText;
        YesButton.onClick.AddListener(() =>
        {
            YesButtonAction();
            CloseWindow();
        });
    }


    private void CloseWindow() 
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
