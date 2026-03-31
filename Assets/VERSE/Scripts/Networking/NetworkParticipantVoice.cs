using System;
using System.Collections;
using System.Collections.Generic;
using Meta.WitAi.TTS.Interfaces;
using Photon.Voice;
using Photon.Voice.Fusion;
using Photon.Voice.Unity;
using POpusCodec.Enums;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.PostProcessing.AmbientOcclusionModel;

namespace VERSE
{
    public class NetworkParticipantVoice : NetworkVoice
    {
        void Start()
        {
            InitVoice(false);

            //Only needed for decode on frame
            /*
            IEnumerator WaitForNetworkClientInterfaceAndVoice()
            {
                yield return new WaitUntil(() => { return NetworkManager.LocalNetworkClientInterface != null; });

                if (NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Researcher)
                {
                    yield return new WaitUntil(() => { return Speaker.RemoteVoice != null; });
                    Speaker.RemoteVoice.FloatFrameDecoded += OnFrameDecoded;
                }
            }

            StartCoroutine(WaitForNetworkClientInterfaceAndVoice());*/ 
        }


        public void ChangeVoice(bool voice) 
        {
            if (HasStateAuthority) Recorder.TransmitEnabled = voice;
        }


        // Problem here is that we are only able to record in the output sample rate of the windows pc speakers
        private void OnAudioFilterRead(float[] data, int channels)
        {
            //if (NetworkManager.LocalNetworkClientInterface != null && NetworkManager.LocalNetworkClientInterface.Object != null && NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Researcher &&
            //    NetworkClientInterface != null && NetworkClientInterface.Object != null && ExperimentManager.ExperimentState >= ExperimentState.Running && Logger.ExperimentLoggingIntialized) 
            if (ExperimentManager.ExperimentState == ExperimentState.Running && NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Researcher 
                && Logger.ExperimentLoggingIntialized && NetworkClientInterface.NetworkAvatar != null)
            {
                Span<float> span = stackalloc float[data.Length/channels];
                for (int i = 0; i < data.Length/channels; ++i)
                {
                    span[i] = data[i*channels];
                }
                Logger.LogAudio(NetworkClientInterface.Username, span);
            }   
        }

        //Problem here is that no sound i sent when having VAD active. Leading to audio files without pauses.But needs way less space.
        /*
        private void OnFrameDecoded(FrameOut<float> frame)
        {
            if (ExperimentManager.ExperimentState == ExperimentState.Running && NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Researcher
                && Logger.ExperimentLoggingIntialized && NetworkClientInterface.NetworkAvatar != null)
            {
                Span<float> span = stackalloc float[frame.Buf.Length / Speaker.RemoteVoice.VoiceInfo.Channels];
                for (int i = 0; i < frame.Buf.Length / Speaker.RemoteVoice.VoiceInfo.Channels; ++i)
                {
                    span[i] = frame.Buf[i * Speaker.RemoteVoice.VoiceInfo.Channels];
                }
                Logger.LogAudio(NetworkClientInterface.Username, span);
            }
        }*/
    }
}