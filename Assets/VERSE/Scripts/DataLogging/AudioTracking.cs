using System.Collections;
using System.Text;
using Photon.Voice;
using Photon.Voice.Unity;
using UnityEngine;

namespace VERSE
{
    public class AudioTracking : MonoBehaviour
    {
        [field: SerializeField]
        private NetworkAvatar NetworkAvatar { get; set; }
        
        private Speaker VoiceSpeaker { get; set; }

        private bool SpeakerWasLinked { get; set; }

        private AudioUtil.LevelMeterFloat LevelMeter { get; set; }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (NetworkAvatar.AvatarVoice != null)
            {
                VoiceSpeaker = NetworkAvatar.AvatarVoice.GetComponent<Speaker>();
                StartCoroutine(CheckSpeakerLinked());
            }
        }


        private IEnumerator CheckSpeakerLinked()
        {
            /*
            // Available
            while (VoiceSpeaker == null) 
            {
                if (NetworkAvatar.AvatarVoice == null)
                {
                    yield return null;
                }
                else 
                {
                    VoiceSpeaker = NetworkAvatar.AvatarVoice.GetComponent<Speaker>();
                }
            }*/

            // Linked
            while (!SpeakerWasLinked)
            {
                if (VoiceSpeaker.IsLinked)
                {
                    InitializeLevelMeter();
                    SpeakerWasLinked = true;
                }
                else
                {
                    yield return null;
                }
            }
        }

        private void OnFloatFrameDecoded(FrameOut<float> frame)
        {
            LevelMeter.Process(frame.Buf);
        }


        private void InitializeLevelMeter()
        {
            VoiceSpeaker.RemoteVoice.FloatFrameDecoded += OnFloatFrameDecoded;
            // as the sampling rate that is given to the level meter is used only for buffer length (divided by two in the code) 
            // one can give it a different sample rate, as long as the photon simulation frames i.e. 32hz - 31.5 ms 
            // also the frame size should probably not be higher than the tick length in photon !
            int bufferLength = (int)(VoiceSpeaker.RemoteVoice.VoiceInfo.SamplingRate * 0.0315 * 2); // frame length * sample rate * 2
            LevelMeter = new AudioUtil.LevelMeterFloat(bufferLength, VoiceSpeaker.RemoteVoice.VoiceInfo.Channels);
        }


        public void GetAudioTrackingData(TrackingData data)
        {
            data.AudioTrackingData = new AudioTrackingData()
            {
                Speaking = VoiceSpeaker != null ? VoiceSpeaker.IsPlaying : false,
                AudioLevel = VoiceSpeaker != null ? (VoiceSpeaker.IsPlaying ? LevelMeter.CurrentAvgAmp : 0 ) : 0,
            };
        }
    }

    public struct AudioTrackingData : ITrackingData
    {
        public bool Speaking { get; set; }
        public float AudioLevel { get; set; }

        public void ToString(StringBuilder sb)
        {
            sb.Append(Speaking); sb.Append(";");
            sb.Append(AudioLevel); sb.Append(";");
        }


        public static string GetTrackingDataHeader()
        {
            string header = string.Empty;
            header += ("Speaking;AudioLevel;");
            return header;
        }
    }
}
