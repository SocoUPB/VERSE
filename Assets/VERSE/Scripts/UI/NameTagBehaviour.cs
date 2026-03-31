using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using VERSE;

public class NameTagBehaviour : MonoBehaviour
{
    [field: SerializeField]
    private TMP_Text TextField { get; set; }

    public Camera CameraToViewFrom { get; set; }

    public string Username { get; set; }

    private Vector3 OffsetFromCenterEye { get; set; } = new Vector3(0, 0.2f, -0.075f);
    
    private Transform NetworkAvatarCenterEye { get; set; }

    private bool ShowNameTag { get; set; }


    // Start is called before the first frame update
    void Start()
    {
        TextField.text = Username;

        NetworkManager.OnNetworkAvatarSetupFinished.AddListener(networkAvatar => 
        { 
            if (networkAvatar.Username == Username) 
            {
                NetworkAvatarCenterEye = networkAvatar.CenterEyeForFollowView;
                ShowNameTag = true;
                TextField.gameObject.SetActive(true);
            } 
        });
        NetworkManager.OnNetworkAvatarDespawned.AddListener(networkAvatar =>
        {
            if (networkAvatar.Username == Username)
            {
                ShowNameTag = false;
                TextField.gameObject.SetActive(false);
            }
        });
    }


    public void ChangeVisibility(bool visible) 
    {
        TextField.gameObject.SetActive(visible);
    }


    void Update()
    {
        if (ShowNameTag)
        {
            //Vector3 position = NetworkAvatarCenterEye.localPosition + OffsetFromCenterEye;
            //transform.position = NetworkAvatarCenterEye.transform.parent.TransformPoint(position);
            transform.position = NetworkAvatarCenterEye.transform.TransformPoint(OffsetFromCenterEye);
            transform.LookAt(CameraToViewFrom.transform);
            transform.Rotate(new Vector3(0, 180, 0));
        }
    }
}
