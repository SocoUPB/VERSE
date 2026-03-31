using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MaximizeScreenButtonBehaviour : MonoBehaviour
{
    [field: SerializeField]
    private Canvas Canvas { get; set; }

    [field: SerializeField]
    private RectTransform ScreenPanel { get; set; }

    [field: SerializeField]
    public VERSE.Timer ExperimentTimerFullscreen { get; set; }

    private bool minimized { get; set; } = true;

    private Vector2 OriginalPosition { get; set; }
    private Vector2 OriginalSizeDelta { get; set; }


    // Update is called once per frame
    void Start()
    {
        Canvas = transform.root.GetComponent<Canvas>();
        OriginalPosition = ScreenPanel.position;
        OriginalSizeDelta = ScreenPanel.sizeDelta;
    }

    
    private void Update()
    {
        if (!minimized && (Input.GetKeyDown(KeyCode.Escape) || (Input.GetKeyDown(KeyCode.Mouse0))))
        {
            ExitFullscreen();
        }
    }

    public void EnterFullscreen()
    {
        ScreenPanel.position = Canvas.transform.position;
        ScreenPanel.sizeDelta = new Vector2(0, 0);
        minimized = !minimized;
        ExperimentTimerFullscreen.SetVisible(true);
    } 

    public void ExitFullscreen() 
    {
        minimized = true;
        ScreenPanel.position = OriginalPosition;
        ScreenPanel.sizeDelta = OriginalSizeDelta;
        ExperimentTimerFullscreen.SetVisible(false);
    }
}
