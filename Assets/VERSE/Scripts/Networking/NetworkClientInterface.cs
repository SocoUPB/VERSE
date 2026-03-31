using Fusion;
using System;
using Unity.VisualScripting;
using UnityEngine;

namespace VERSE
{
    /// <summary>
    /// NetworkClientInterface
    /// </summary>
    public class NetworkClientInterface : NetworkBehaviour, IAfterSpawned, IDespawned, IAfterAllTicks, IBeforeAllTicks
    {
        [Networked, Capacity(32)]
        public string Username { get; set; }

        [Networked]
        public ClientType ClientType { get; set; }

        private ExperimentManager ExperimentManager { get; set; }

        private NetworkManager NetworkManager { get; set; }

        public NetworkAvatar NetworkAvatar { get; set; }

        public NetworkVoice NetworkVoice { get; set; }


        public void AfterSpawned()
        {
            ExperimentManager = FindObjectOfType<ExperimentManager>();
            NetworkManager = FindObjectOfType<NetworkManager>();
            NetworkManager.OnNetworkClientInterfaceSpawned.Invoke(this);
        }


        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            //Despawned(...) gets called slightly before OnDestroy (it gets called on a despawn invoke, runner shutdown and also on a disconnect(closing unity directly used as disconnect to test))
            //After Despawned(...) is called, accessing networked member variables might(nearly 100% of the time) result in an exception, but the object itself is still there until OnDestroy()
            //is called (happens closely after Despawned() but other code might be run inbetween -> opens window to access networked variables -> exception)
            NetworkManager.OnNetworkClientInterfaceDespawned.Invoke(this);
        }


        public void BeforeAllTicks(bool resimulation, int tickCount)
        {
            if (HasStateAuthority)
            {
                NetworkManager.OnBeforeAllFixedNetworkUpdates.Invoke();
            }
        }


        public void AfterAllTicks(bool resimulation, int tickCount)
        {
            if (HasStateAuthority)
            {
                NetworkManager.OnAfterAllFixedNetworkUpdates.Invoke();
            }
        }



        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        public void RPC_InitializeExperimentParticipant(string avatarURL, string fallbackAvatar, AvatarControllerType controllerType, int spawnIndex) 
        {
            StartCoroutine(ExperimentManager.InitializeExperimentParticipant(Username, avatarURL, fallbackAvatar, controllerType, spawnIndex));
        }


        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        public void RPC_StartExperimentParticipant()
        {
            ExperimentManager.StartExperimentParticipant();
        }



        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        public void RPC_StopExperimentParticipant() 
        { 
            ExperimentManager.StopExperimentParticipant();
        }



        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        public void RPC_RecenterAvatar() 
        {
            NetworkAvatar.Recenter();
        }



        [Rpc(sources: RpcSources.All, targets: RpcTargets.All)]
        public void RPC_ChangeAvatarVisibility(bool visible)
        {
            // Visibility changes for participant clients
            if (NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Participant) 
            {
                NetworkAvatar.ChangeVisibility(visible);
            }
            // Transparency changes for researcher client
            if (NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Researcher)
            {
                NetworkAvatar.ChangeTransparency(visible);
            }
        }



        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        public void RPC_ChangeAvatarVoice(bool voice)
        {
            if (NetworkVoice != null) NetworkVoice.TransmitEnabled = voice;
        }

      
    }


    public enum ClientType
    {
        Participant,
        Researcher,
        Hybrid,
    }
}