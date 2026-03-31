using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using VERSE;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class ScreenPanelBehaviour : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool Hovering { get; private set; }

    public static GameObject HoveredScreenPanel { get; private set; } //basically a lock.

    public Camera Camera { get; set; }

    public int CameraIndex { get; set;}

    private RenderTexture RenderTexture { get; set; }

    private Vector2? LastCursorPositionBeforeRightClick { get; set; } = null;


    private void Awake()
    {
        RenderTexture = (RenderTexture)GetComponent<RawImage>().texture;
    }


    void Update()
    {
        if (Hovering && Input.GetMouseButton((int)MouseButton.Right))
        {
            FollowViewButtonBehaviour.DisableFollowView(CameraIndex);

            Cursor.visible = false;
            if (LastCursorPositionBeforeRightClick == null)
            {
                LastCursorPositionBeforeRightClick = Mouse.current.position.value;
            }
            else
            {
                Mouse.current.WarpCursorPosition(LastCursorPositionBeforeRightClick.Value);
            }
        }
        // Stops the cursor from escaping the hovering panel while right clicking inbetween frames when moving the cursor to fast.
        else if (Input.GetMouseButton((int)MouseButton.Right) && LastCursorPositionBeforeRightClick != null)
        {
            Mouse.current.WarpCursorPosition(LastCursorPositionBeforeRightClick.Value);
        }
        else 
        {
            LastCursorPositionBeforeRightClick = null;
            if (HoveredScreenPanel == null || !Input.GetMouseButton((int)MouseButton.Right) ) Cursor.visible = true; 
        }
    }


    private void OnEnable()
    {
        Camera.targetTexture = RenderTexture;
        Camera.gameObject.GetComponent<CameraMovement>().CurrentRenderScreen = this;
        Camera.gameObject.SetActive(true);
    }


    private void OnDisable()
    {
        //HoveringAnyScreenPanel = false;
    }


    public void OnPointerEnter(PointerEventData pointerEventData) 
    {
        if (HoveredScreenPanel == null)
        {
            Hovering = true;
            HoveredScreenPanel = this.gameObject;
        }
    }


    public void OnPointerExit(PointerEventData pointerEventData) 
    {
        if (HoveredScreenPanel == this.gameObject && !Input.GetMouseButton((int)MouseButton.Right))
        {
            Hovering = false;
            HoveredScreenPanel = null;
        }
    }
}
  