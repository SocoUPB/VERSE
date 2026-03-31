using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Fusion;
using System.Runtime.CompilerServices;


namespace VERSE
{
    public class ParticipantPanelBehaviour : MonoBehaviour
    {
        public ResearcherViewController ResearcherView { get; set; }

        public string Username { get; set; }

        public NetworkClientInterface NetworkClient { get => NetworkManager.GetNetworkClientInterface(Username); }


        [field: Header("UI Elements")]
        [field: SerializeField]
        private TMP_Text UsernameTextField { get; set; }

        [field: SerializeField]
        public Button VisibleButton { get; set; }

        [field: SerializeField]
        public Button VoiceButton { get; set; }

        [field: SerializeField]
        public Button InteractionButton { get; set; }

        [field: SerializeField]
        private Button EyeTrackingVisualizedButton { get; set; }

        [field: SerializeField]
        private Button BodyTrackingVisualizedButton { get; set; }

        [field: SerializeField]
        private Button PlaceholderButton { get; set; }

        [field: SerializeField]
        public FollowViewButtonBehaviour FollowViewButton { get; set; }

        [field: SerializeField]
        private Button RecenterButton { get; set; }


        //Button states
        private bool AvatarVisible { get; set; }

        private bool AvatarVoice { get; set; }

        private bool InteractionEnabled { get; set; }

        private bool EyeTrackingVisualized { get; set; }

        private bool BodyTrackingVisualized { get; set; }

     
        private PanelFormat PanelFormat { get; set; } = PanelFormat.normal;


        private float minimizedSize = 250f;
        private float normalSize = 480f;
        private float maximizedSize = 655f;


        private void Start()
        {
            UsernameTextField.text = Username;
            SwitchState(false);
            NetworkManager.OnNetworkAvatarSetupFinished.AddListener(networkAvatar => { if (networkAvatar.Username == Username) ApplyPanelStateToNetworkAvatar(); SwitchState(true); });
            NetworkManager.OnNetworkClientInterfaceDespawned.AddListener((client) => 
            {
                if (client.Username == Username)
                {
                    foreach (var networkClient in NetworkManager.GetNetworkClientInterfaces())
                    {
                        if (networkClient != client && networkClient.Username == client.Username)
                        {
                            return;
                        }
                    }
                    SwitchState(false);
                }
            });
        }



        private void SwitchState(bool interactable) 
        {
            VisibleButton.interactable = interactable;
            VoiceButton.interactable = interactable;
            InteractionButton.interactable = interactable;
            EyeTrackingVisualizedButton.interactable = interactable;
            BodyTrackingVisualizedButton.interactable = interactable;
            PlaceholderButton.interactable = interactable;
            FollowViewButton.GetComponent<Button>().interactable = interactable;
            RecenterButton.interactable = interactable;
        }


        public void ApplyPanelStateToNetworkAvatar() 
        {
            // The network avatar normally spawns without any ability to do anything except move,
            // that means it is invisible, muted and interactions disabled. Also nothing is visualized on default.
            // for the respawn of avatars that are still in the session and thus only respawned on a single reconnecting client the state is set in AfterSpawned
            if (AvatarVisible) NetworkClient.RPC_ChangeAvatarVisibility(AvatarVisible);
            if (AvatarVoice) NetworkClient.RPC_ChangeAvatarVoice(AvatarVoice); ;
            if (InteractionEnabled) ;
            if (EyeTrackingVisualized) NetworkClient.NetworkAvatar.VisualizeEyeTracking(EyeTrackingVisualized);
            if (BodyTrackingVisualized) NetworkClient.NetworkAvatar.VisualizeBodyTracking(BodyTrackingVisualized);
        }



        public void ChangeAvatarVisibility(bool setVisible) 
        {
            AvatarVisible = setVisible;
            ChangeButton(VisibleButton, setVisible, setVisible ? "Visible" : "Invisible");
            NetworkClient.RPC_ChangeAvatarVisibility(setVisible);
            Logger.LogEvent($"{Username} is now {(setVisible ? "visible" : "invisible")}.");
        }



        public void ChangeAvatarVisibility()
        {
            AvatarVisible = !AvatarVisible;
            ChangeButton(VisibleButton, AvatarVisible, AvatarVisible ? "Visible" : "Invisible");
            NetworkClient.RPC_ChangeAvatarVisibility(AvatarVisible);
            Logger.LogEvent($"{Username} is now {(AvatarVisible ? "visible" : "invisible")}.");
        }



        public void ChangeAvatarVoice(bool enableVoice)
        {
            AvatarVoice = enableVoice;
            ChangeButton(VoiceButton, enableVoice, enableVoice ? "Unmuted" : "Muted");
            NetworkClient.RPC_ChangeAvatarVoice(enableVoice);
            Logger.LogEvent($"{Username} is now {(enableVoice ? "unmuted" : "muted")}.");
        }



        public void ChangeAvatarVoice()
        {
            AvatarVoice = !AvatarVoice;
            ChangeButton(VoiceButton, AvatarVoice, AvatarVoice ? "Unmuted" : "Muted");
            NetworkClient.RPC_ChangeAvatarVoice(AvatarVoice);
            Logger.LogEvent($"{ Username} is now { (AvatarVoice ? "unmuted" : "muted") }.");
        }



        public void ChangeInteractionEnabled()
        {
            InteractionEnabled = !InteractionEnabled;
            ChangeButton(InteractionButton, InteractionEnabled, InteractionEnabled ? "Enabled" : "Disabled");
        }



        public void ChangeEyeTrackingVisualized() 
        {
            EyeTrackingVisualized = !EyeTrackingVisualized;
            ChangeButton(EyeTrackingVisualizedButton, EyeTrackingVisualized, EyeTrackingVisualized ? "Disabled" : "Enabled");
            NetworkClient.NetworkAvatar.VisualizeEyeTracking(EyeTrackingVisualized);

            Logger.LogEvent($"Eye tracking visualization {(EyeTrackingVisualized ? "enabled" : "disabled")}.");
        }



        public void ChangeBodyTrackingVisualized() 
        {
            ChangeButton(BodyTrackingVisualizedButton, BodyTrackingVisualized, BodyTrackingVisualized ? "Disabled" : "Enabled");
            BodyTrackingVisualized = !BodyTrackingVisualized;
            NetworkClient.NetworkAvatar.VisualizeBodyTracking(BodyTrackingVisualized);
            Logger.LogEvent($"Body tracking visualization {(BodyTrackingVisualized ? "enabled" : "disabled")}.");
        }



        public void ChangeButton(Button button, bool active_colour, string text) 
        {
            if (active_colour)
            {
                button.GetComponent<Image>().color = Constants.UI_COLOR_BLUE;
            }
            else
            {
                button.GetComponent<Image>().color = Constants.SETTING_INACTIVE_INTERACTABLE_USER_INTERFACE_ELEMENT_COLOR;
            }
            button.transform.GetChild(0).gameObject.GetComponent<TMP_Text>().text = text;
        }


        public void ShrinkParticipantPanel()
        {
            switch (PanelFormat)
            {
                case PanelFormat.normal:
                    PanelFormat = PanelFormat.minimized;
                    this.GetComponent<RectTransform>().sizeDelta = new Vector2(0, minimizedSize); // x is the size so that only the username and recenter is visible
                    break;
                case PanelFormat.maximized:
                    PanelFormat = PanelFormat.normal;
                    this.GetComponent<RectTransform>().sizeDelta = new Vector2(0, normalSize); // x is the size so that only the username and recenter is visible
                    break;
            }
        }


        public void ExpandParticipantPanel()
        {
            switch (PanelFormat)
            {
                case PanelFormat.minimized:
                    PanelFormat = PanelFormat.normal;
                    this.GetComponent<RectTransform>().sizeDelta = new Vector2(0, normalSize); // x is the size so that only the username and recenter is visible
                    break;
                case PanelFormat.normal:
                    PanelFormat = PanelFormat.maximized;
                    this.GetComponent<RectTransform>().sizeDelta = new Vector2(0, maximizedSize); // x is the size so that only the username and recenter is visible
                    break;
            }
        }



        public void RecenterAvatar()
        {
            NetworkClient.RPC_RecenterAvatar();
            Logger.LogEvent($"{Username} was recentered.");
        }
    }


    enum PanelFormat : byte
    {
        normal = 0,
        minimized = 1,
        maximized = 2,
    } 
}