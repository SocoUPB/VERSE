using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;
using Photon.Voice.Unity;
using Photon.Voice.Fusion;
using System.Linq;

namespace VERSE {

    public class NetworkVoice : NetworkBehaviour, IAfterSpawned
    {
        protected NetworkManager NetworkManager { get; set; }

        protected NetworkClientInterface NetworkClientInterface { get; set; }

        [field: SerializeField]
        protected Recorder Recorder { get; set; }

        [field: SerializeField]
        protected Photon.Voice.Unity.Speaker Speaker { get; set; }

        [field: SerializeField]
        protected AudioSource Audio { get; set; }

        public bool TransmitEnabled { get => Recorder.TransmitEnabled; set => Recorder.TransmitEnabled = value; }


        public void AfterSpawned()
        {
            NetworkManager = FindFirstObjectByType<NetworkManager>();
            foreach (var networkClient in NetworkManager.GetNetworkClientInterfaces())
            {
                if (networkClient.Object.StateAuthority == Object.StateAuthority)
                {
                    networkClient.NetworkVoice = this;
                    NetworkClientInterface = networkClient;
                }
            }
        }



        protected void InitVoice(bool enableRecorderTransmit)
        {
            Speaker.enabled = true;

            //If there is a recorder and speaker component on a network (voice) object that is spawned the recorder and speaker automatically link if they are enabled.
            //If they are not enabled one has to call AddRecorder and AddSpeaker. So we could just enabled the Recorder and Speaker but imo its better to have the 
            //code snippet here at least in the beginning (as we start working with voice and also as we possibly need multiple recorders later on). Further having
            //the recorder active on a non local client does not lead to any transmission of audio.
            if (HasStateAuthority)
            {
                Recorder.enabled = true;
                NetworkManager.AddAndLinkRecorderSpeaker(Recorder, Recorder.UserData, Speaker);
            }
        }
    }
}