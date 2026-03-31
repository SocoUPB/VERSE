using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace VERSE 
{ 
    public class ParticipantMenuController : MonoBehaviour
    {
        [field: SerializeField]
        private UserInterfaceManager UserInterfaceManager { get; set; }

        [field: Header("UI Elements")]
        [field:SerializeField]
        private TMP_Dropdown ClientTypeDropdown { get; set; }

        [field: SerializeField]
        private TMP_InputField UsernameInputField { get; set; }

        [field: SerializeField]
        private TMP_InputField SessioncodeInputField { get; set; }

        [field: SerializeField]
        private TMP_Dropdown ServerRegionDropdown { get; set; }


        public void Load(StartViewController LoginMenu) 
        { 
            ClientTypeDropdown.value = (int)LoginMenu.ClientType;
            UsernameInputField.text = LoginMenu.Username;
            SessioncodeInputField.text = LoginMenu.SessionCode;
            ServerRegionDropdown.value = (int)LoginMenu.ServerRegion;
            gameObject.SetActive(true);
        }

        // Called when Button (Return) is pressed
        public void ReturnToStartView()
        {
            UserInterfaceManager.ReturnToStartView();
            gameObject.SetActive(false);
        }

        // Called when Button (Start VR) is pressed
        public void StartVR()
        {
            UserInterfaceManager.StartVR();
        }
    }
}