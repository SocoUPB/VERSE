using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

namespace VERSE
{
    public class CameraPositionButton : MonoBehaviour, IPointerClickHandler
    {
        [field: SerializeField]
        public Camera[] Cameras { get; set; }

        [field: SerializeField]
        public TMP_Text ButtonText { get; set; }

        public Transform CameraPosition { get; set; }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                FollowViewButtonBehaviour.DisableFollowView(0);
                Cameras[0].transform.position = CameraPosition.position;
                Cameras[0].transform.rotation = CameraPosition.rotation;
            }
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                FollowViewButtonBehaviour.DisableFollowView(1);
                Cameras[1].transform.position = CameraPosition.position;
                Cameras[1].transform.rotation = CameraPosition.rotation;
            }
        }
    }
}