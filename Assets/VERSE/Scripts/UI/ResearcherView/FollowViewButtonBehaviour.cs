using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System;

namespace VERSE
{
    public class FollowViewButtonBehaviour : MonoBehaviour, IPointerClickHandler
    {
        private NetworkAvatar NetworkAvatar { get => ParticipantPanel.NetworkClient?.NetworkAvatar; }

        [field: SerializeField]
        private ParticipantPanelBehaviour ParticipantPanel{ get; set; }

        [field: SerializeField]
        public Camera[] Cameras { get; set; }

        public Transform CameraPosition { get; set; }

        [field: SerializeField]
        private bool FollowingPlayerPrimaryCam { get; set; } = false;

        [field: SerializeField]
        private bool FollowingPlayerSecondaryCam { get; set; } = false;

        [field: SerializeField]
        private static GameObject CurrentUserForPrimaryCam { get; set; }

        [field: SerializeField]
        private static GameObject CurrentUserForSecondaryCam { get; set; }


        public static void DisableFollowView(int cameraIndex) 
        {
            if (cameraIndex == 0)
            {
                CurrentUserForPrimaryCam = null;
            }
            else
            { 
                CurrentUserForSecondaryCam = null;
            }
        }


        private void Update()
        {
            if (NetworkAvatar == null) return;
            // possible way better with events
            if (CurrentUserForPrimaryCam != this.gameObject && FollowingPlayerPrimaryCam) // If something doesn't work just remove the && FollowingPlayerPrimaryCam here and below the FollowingPlayerSecondaryCam (l.59)
            {
                FollowingPlayerPrimaryCam = false;
                Cameras[0].transform.rotation = Quaternion.Euler(Cameras[0].transform.rotation.eulerAngles.x, Cameras[0].transform.rotation.eulerAngles.y, 0);
            }
            if (CurrentUserForSecondaryCam != this.gameObject && FollowingPlayerSecondaryCam)
            {
                FollowingPlayerSecondaryCam = false;
                Cameras[1].transform.rotation = Quaternion.Euler(Cameras[1].transform.rotation.eulerAngles.x, Cameras[1].transform.rotation.eulerAngles.y, 0);
            }

            if (FollowingPlayerPrimaryCam && CurrentUserForPrimaryCam == this.gameObject) 
            {
                Cameras[0].transform.position = NetworkAvatar.CenterEyeForFollowView.position;
                Cameras[0].transform.rotation = NetworkAvatar.CenterEyeForFollowView.rotation;
            }
            if (FollowingPlayerSecondaryCam && CurrentUserForSecondaryCam == this.gameObject) 
            {
                Cameras[1].transform.position = NetworkAvatar.CenterEyeForFollowView.position;
                Cameras[1].transform.rotation = NetworkAvatar.CenterEyeForFollowView.rotation;
            }
        }


        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                if (!FollowingPlayerPrimaryCam) 
                {
                    Debug.Log("Left View Following Started");
                    CurrentUserForPrimaryCam = this.gameObject;
                }
                else 
                {
                    Debug.Log("Left View Following Stopped");
                    CurrentUserForPrimaryCam = null;
                }
                
                FollowingPlayerPrimaryCam = !FollowingPlayerPrimaryCam;
            }
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                Debug.Log("Clicked Follow View Right");
                if (!FollowingPlayerSecondaryCam)
                {
                    Debug.Log("Right View Following Started");
                    CurrentUserForSecondaryCam = this.gameObject;
                }
                else
                {
                    Debug.Log("Right View Following Stopped");
                    CurrentUserForSecondaryCam = null;
                }

                FollowingPlayerSecondaryCam = !FollowingPlayerSecondaryCam;
            }
        }
    }
}