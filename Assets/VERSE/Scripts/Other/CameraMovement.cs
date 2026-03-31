using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class CameraMovement : MonoBehaviour
{
    public ScreenPanelBehaviour CurrentRenderScreen {  get; set; }

    public float MovementSpeed {  get; set; } = 1.5f;
    public float MovementSpeedBosted { get; set; } = 3.0f;
    public float MouseSens { get; set; } = 1f;
    public float MouseZoomSpeedMultiplier { get; set; } = 30f;   


    // Update is called once per frame
    void Update()
    {
        
        if ((CurrentRenderScreen?.Hovering ?? false) && Input.GetMouseButton((int)MouseButton.Right)) 
        {
            Vector3 movementVec = Vector3.zero;

            float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? MovementSpeedBosted : MovementSpeed;
            // Movement     
            if (Input.GetKey(KeyCode.W)) { movementVec += transform.forward; }
            if (Input.GetKey(KeyCode.S)) { movementVec -= transform.forward; }
            if (Input.GetKey(KeyCode.A)) { movementVec -= transform.right; }
            if (Input.GetKey(KeyCode.D)) { movementVec += transform.right; }
            if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space)) { movementVec += transform.up; }
            if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftControl)) { movementVec -= transform.up; }

            transform.position += movementVec.normalized * currentSpeed * Time.deltaTime;

            //MouseZoom
            transform.position += transform.forward * Input.mouseScrollDelta.y * Time.deltaTime * MouseZoomSpeedMultiplier;

            // Rotation
            transform.rotation *= Quaternion.AngleAxis( -Input.GetAxis("Mouse Y") * MouseSens, Vector3.right); // Pitch

            transform.rotation = Quaternion.Euler( transform.eulerAngles.x, transform.eulerAngles.y + Input.GetAxis("Mouse X") * MouseSens, transform.eulerAngles.z ); //Yaw   
        }
    }
}
