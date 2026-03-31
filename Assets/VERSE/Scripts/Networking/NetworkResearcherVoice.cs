using System;
using System.Collections;
using Fusion;
using Photon.Voice;
using Photon.Voice.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace VERSE
{
    public class NetworkResearcherVoice : NetworkVoice
    {
        private Image PushToTalkIndicator { get; set; }

        AudioClip audioClip;
        

        int previousMicrophonePosition = 0;

        int currentMicrophonePosition = 0;
        
        int samplesToRead = 0;  

        private float[] audioBuffer;

        private float[] zeroBuffer;


        void Start()
        {
            if (HasStateAuthority)
            {
                PushToTalkIndicator = GameObject.Find("PushToTalkIndicator").GetComponent<Image>();
            }
            InitVoice(enableRecorderTransmit:true);

            audioClip = Microphone.Start(string.Empty, true, 1, (int)Recorder.SamplingRate);

            audioBuffer = new float[(int)Recorder.SamplingRate]; // one second long
            zeroBuffer = new float[(int)Recorder.SamplingRate];
        }

        void Update()
        {
            if (HasStateAuthority)
            {
                if (Input.GetKey(KeyCode.LeftAlt))
                {
                    PushToTalkIndicator.enabled = true;
                    base.Recorder.TransmitEnabled = true;
                }
                else
                {
                    PushToTalkIndicator.enabled = false;
                    base.Recorder.TransmitEnabled = false;
                }
            }

            if(NetworkClientInterface != null && NetworkClientInterface.Object.Runner.IsConnectedToServer && NetworkClientInterface.ClientType == ClientType.Researcher &&
                ExperimentManager.ExperimentState >= ExperimentState.Running && Logger.ExperimentLoggingIntialized) 
            {
                currentMicrophonePosition = Microphone.GetPosition(null);
                samplesToRead = currentMicrophonePosition - previousMicrophonePosition;
                if (samplesToRead < 0) samplesToRead += audioClip.samples;
                previousMicrophonePosition = currentMicrophonePosition;

                if (Recorder.TransmitEnabled)
                {
                    audioClip.GetData(audioBuffer, currentMicrophonePosition);
                    Span<float> span = audioBuffer.AsSpan(0, samplesToRead);
                    Logger.LogAudio(NetworkManager.LocalNetworkClientInterface.Username, span);
                }
                else
                {
                    Span<float> span = zeroBuffer.AsSpan(0, samplesToRead);
                    Logger.LogAudio(NetworkManager.LocalNetworkClientInterface.Username, span);
                }
            }
        }
    }
}