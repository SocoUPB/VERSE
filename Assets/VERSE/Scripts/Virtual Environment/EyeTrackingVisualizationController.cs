using System.Collections.Generic;
using Fusion;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using VERSE;

namespace VERSE 
{
    public class EyeTrackingVisualizationController : VirtualEnvironmentController
    {
        private NetworkManager NetworkManager;
        private List<NetworkAvatar> OtherNetworkAvatars = new List<NetworkAvatar>();

        private void Start()
        {
            NetworkManager = FindFirstObjectByType<NetworkManager>();
            NetworkManager.OnNetworkAvatarSetupFinished.AddListener(AddNetworkAvatar);
            foreach (NetworkClientInterface nci in NetworkManager.GetNetworkClientInterfaces()) 
            {
                if (nci.ClientType == ClientType.Participant && !nci.HasStateAuthority)
                {
                    if (nci.NetworkAvatar != null) 
                    {
                        OtherNetworkAvatars.Add(nci.NetworkAvatar);
                    }
                }
            }
        }


        private void AddNetworkAvatar(NetworkAvatar networkAvatar)
        {
            if (!OtherNetworkAvatars.Contains(networkAvatar) && !networkAvatar.HasStateAuthority) 
            {
                OtherNetworkAvatars.Add(networkAvatar);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1)) 
            {
                RPC_LogActivation(NetworkManager.LocalNetworkClientInterface.Username, false);
                RPC_LogActivation(NetworkManager.LocalNetworkClientInterface.Username, true);
            }
        }


        public void EnableEyeTrackingVisualization(TMP_Text buttonText) 
        {
            Debug.Log("enable eye trakcing button pressed");
            Debug.Log(ExperimentManager.ExperimentState);
            if (ExperimentManager.ExperimentState == ExperimentState.Running) 
            {
                bool enable = false;

                switch (buttonText.text)
                {
                    case "Enable":
                        buttonText.text = "Disable";
                        enable = true;
                        break;

                    case "Disable":
                        buttonText.text = "Enable";
                        enable = false;
                        break;
                }

                foreach (NetworkAvatar avatar in OtherNetworkAvatars)
                {
                    avatar.AvatarDataTracker.VisualizeEyeTracking(enable, false);
                }

                RPC_LogActivation(NetworkManager.LocalNetworkClientInterface.Username, enable);
            }
        }


        [Rpc(sources: RpcSources.All, targets: RpcTargets.All)]
        public void RPC_LogActivation(string name, bool activated)
        {
            if (NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Researcher)
            {
                Logger.LogEvent($"{name} set eye gaze visualization to {activated}");
            }
        }



        public override void Setup(ICustomEnvironmentSettings environmentSettings)
        {
            //NO need to setup anything
        }
    }
}

