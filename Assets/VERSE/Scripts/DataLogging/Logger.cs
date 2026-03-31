using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Photon.Voice;
using POpusCodec.Enums;
using UnityEngine;

namespace VERSE 
{ 
    public class Logger : MonoBehaviour 
    {
        private static StreamWriter DebugWriter;
        private static StreamWriter EventWriter;
        private static StreamWriter TrackingDataWriter;
        private static StringBuilder stringBuilder = new StringBuilder(4096);
        private static Dictionary<string, BinaryWriter> BinaryWriters = new Dictionary<string, BinaryWriter>();

        private static string CurrentExperimentLogPath;

        private static int bufferSizeInBitPerParticipant = 128000;

        public static bool ExperimentLoggingIntialized = false;



        private void Awake()
        {
            if (!Directory.Exists(Constants.DEBUG_LOG_PATH)) 
            {
                Directory.CreateDirectory(Constants.DEBUG_LOG_PATH);
            }
            string debugFileName = Path.Combine(Constants.DEBUG_LOG_PATH, $"Debug_{System.DateTime.Now.ToString(Constants.TIMESTAMP_FORMAT_FOR_FILE_NAMES)}.txt");
            
            DebugWriter = new StreamWriter(debugFileName, false, Encoding.UTF8);
            Debug.Log($"Autoflush property: {DebugWriter.AutoFlush}");
        }

        private void OnDestroy()
        {
           // Thread.Sleep(TimeSpan.FromSeconds(5));
            Debug.Log("logger is destroyed");
            DebugWriter?.Close();
            EventWriter?.Close();
            // wait task den wir in klasse speichern jedes mal wenn wir awaiten falls wir async flushen 
            TrackingDataWriter?.Close();
        }


        public static void InitializeExperimentLogging(ExperimentSettings settings)
        {
            //Create files and stream writers
            if (!Directory.Exists(Constants.EXPERIMENTS_LOG_PATH)) 
            {
                Directory.CreateDirectory(Constants.EXPERIMENTS_LOG_PATH);
            }
            CurrentExperimentLogPath = Path.Combine(Constants.EXPERIMENTS_LOG_PATH, DateTime.Now.ToString(Constants.TIMESTAMP_FORMAT_FOR_FILE_NAMES));
            Debug.Log(CurrentExperimentLogPath);
            Directory.CreateDirectory(CurrentExperimentLogPath);

            string EventLogPath = Path.Combine(CurrentExperimentLogPath, "EventLog.txt");
            string TrackingDataLog = Path.Combine(CurrentExperimentLogPath, "TrackingDataLog.csv");

            EventWriter = new StreamWriter(EventLogPath);
            TrackingDataWriter = new StreamWriter(TrackingDataLog, true, Encoding.UTF8, bufferSizeInBitPerParticipant * (settings.Participants.Count > 0 ? settings.Participants.Count : 1));
            
            if (!NetworkManager.OfflineMode) InitializeAudioRecording(settings.Researcher, settings.Participants);
            
            stringBuilder.Append("Timestamp;");
            foreach (var participant in settings.Participants)
            {
                stringBuilder.Append(TrackingData.GetTrackingDataHeader());
            }
            TrackingDataWriter.WriteLine(stringBuilder.ToString());
            TrackingDataWriter.Flush();


            //StartAsyncFlushingForTrackingData();
            stringBuilder.Clear();
            ExperimentLoggingIntialized = true;

            LogEvent(settings);
        }


        public static void StopExperimentLogging()
        {
            ExperimentLoggingIntialized = false;
            EventWriter.Close();
            TrackingDataWriter.Close();
            if (!NetworkManager.OfflineMode) StopAudioRecording();
        }


        #region Audio Recording
        private static void InitializeAudioRecording(string researcherName, List<string> participantNames) 
        { 
            BinaryWriters.Add(researcherName, new BinaryWriter(File.Open(Path.Combine(CurrentExperimentLogPath, $"Recording_Researcher_{researcherName}.wav"), FileMode.Create)));
            IntializeWavHeader(researcherName);
            foreach (var participantName in participantNames)
            {
                BinaryWriters.Add(participantName, new BinaryWriter(File.Open(Path.Combine(CurrentExperimentLogPath, $"Recording_Participant_{participantName}.wav"), FileMode.Create)));
                IntializeWavHeader(participantName);
            }
        }


        private static void IntializeWavHeader(string name) 
        {
            BinaryWriter writer = BinaryWriters[name];
            int samplingRate = 0;

            if (NetworkManager.GetNetworkClientInterface(name).ClientType == ClientType.Researcher)
            {
                var recorder = NetworkManager.GetNetworkClientInterface(name).NetworkVoice.GetComponent<Photon.Voice.Unity.Recorder>();
                samplingRate = (int)recorder.SamplingRate;
            }
            if (NetworkManager.GetNetworkClientInterface(name).ClientType == ClientType.Participant) 
            {
                //var voiceInfo = NetworkManager.GetNetworkClientInterface(name).NetworkVoice.GetComponent<Photon.Voice.Unity.Speaker>().RemoteVoice.VoiceInfo;
                samplingRate = samplingRate = UnityEngine.AudioSettings.outputSampleRate;
                //voiceInfo.SamplingRate;

                Debug.Log(samplingRate);
                //Debug.Log($"Photon sampling rate: {voiceInfo.SamplingRate}");
            }
            
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(0); //Size that needs to be set at the end -> full length - 8
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                
            writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)3); // float pcm audio format 
            writer.Write((short)1); // num channels
            writer.Write(samplingRate);
            writer.Write(samplingRate * 1 * 4); // sampling rate * channels * number of bytes in data type
            writer.Write((short)(1 * 4)); // block align => channels * bytes in float
            writer.Write((short)32); // bits per sample => bits in float

            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(0); //Size that needs to be set at the end -> full length - 44
        }


        public static void LogAudio(string name, Span<float> audioData) 
        {
            Span<byte> byteSpan = MemoryMarshal.AsBytes(audioData);
            BinaryWriters[name].Write(byteSpan);
        }


        private static void StopAudioRecording() 
        {
            foreach(BinaryWriter writer in BinaryWriters.Values) 
            {
                writer.Seek(4, SeekOrigin.Begin);
                writer.Write((int)writer.BaseStream.Length - 8);
                writer.Seek(40, SeekOrigin.Begin);
                writer.Write((int)writer.BaseStream.Length - 44);
                writer.Close();
            }
            BinaryWriters.Clear();
        }
        #endregion





        public static void LogDebug(string debugMsg, bool logInUnityEditor = true)
        {
            if (logInUnityEditor) Debug.Log(debugMsg);
            DebugWriter.WriteLine(DateTime.Now.ToString(Constants.TIMESTAMP_FORMAT_WITH_MS) + ": " + debugMsg);
        }


        private static void LogEvent(ExperimentSettings data) 
        {
            Logger.LogEvent($"VERSE Version {Constants.VERSION_NUMBER}");
            Logger.LogEvent($"Experiment initialized with the following settings: \n {JsonConvert.SerializeObject(data, Formatting.Indented)} \n");
        }
        

        public static void LogEvent(string msg)
        {
            EventWriter.WriteLine(DateTime.Now.ToString(Constants.TIMESTAMP_FORMAT_WITH_MS) + ": " + msg);
        }


        public static void LogEvent(string msg, string userIdentifier) 
        {
            EventWriter.WriteLine(DateTime.Now.ToString(Constants.TIMESTAMP_FORMAT_WITH_MS) + ": " + userIdentifier + " - " + msg);
        }


        public static void LogTrackingData(TrackingData[] data)
        {
            stringBuilder.Append(DateTime.Now.ToString(Constants.TIMESTAMP_FORMAT_WITH_MS));
            stringBuilder.Append(";");
            foreach (TrackingData trackingData in data)
            { 
                trackingData.ToString(stringBuilder);
            }
            stringBuilder.Length--; //removing trailing ";"
            string trackingDataString = stringBuilder.ToString();
            //currentNumOfBitsInBuffer += Encoding.Unicode.GetByteCount(trackingDataString);
            TrackingDataWriter.WriteLine(trackingDataString);
            stringBuilder.Clear();
        }

        #region Possible Asynchronous Logging 
        ////Stuff for possible AsyncFlushing.
        //private static int limitWhenToFlushAsync = bufferSizeInBitPerParticipant / 3;
        //private static int currentNumOfBitsInBuffer = 0;

        //private static int delayBeforeCheckingIfLimitWhenToFlushAsyncIsReachedMs = 100;

        //public static async void StartAsyncFlushingForTrackingData()
        //{
        //    while (ExperimentLoggingIntialized)
        //    {
        //        if (currentNumOfBitsInBuffer >= limitWhenToFlushAsync)
        //        {
        //            Debug.Log($"AsyncFlushed at {currentNumOfBitsInBuffer} of {bufferSizeInBitPerParticipant} in Buffer");
        //            currentNumOfBitsInBuffer = 0;
        //            await TrackingDataWriter.FlushAsync();
        //        }
        //        await Task.Delay(delayBeforeCheckingIfLimitWhenToFlushAsyncIsReachedMs);
        //    }
        //}
        #endregion
    }
}
