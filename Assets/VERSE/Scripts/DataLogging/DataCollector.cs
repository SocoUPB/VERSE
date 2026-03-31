using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;
using Unity.XR.CoreUtils.Collections;

namespace VERSE
{
    public class DataCollector : MonoBehaviour
    {
        private int CurrentTrackableAvatars { get; set; }

        private (string identifier, AvatarDataTracker tracker)[] TrackableAvatars { get; set; }

        private TrackingData[] TrackingData { get; set; }

        private EyeTrackingTargetScene[] EyeTrackingTargetsInScene { get; set; }


        public void SetupDataCollector(ExperimentSettings settings)
        {
            TrackableAvatars = new (string identifier, AvatarDataTracker)[settings.Participants.Count];
         
            TrackingData = new TrackingData[settings.Participants.Count];

            for (int i = 0; i < settings.Participants.Count; ++i)
            {
                TrackableAvatars[i].identifier = settings.Participants[i];
                TrackingData[i] = new TrackingData();
                TrackingData[i].Identifier = settings.Participants[i];
            }
            NetworkManager.OnNetworkAvatarSetupFinished.AddListener(AddTrackingTarget);
            NetworkManager.OnNetworkAvatarDespawned.AddListener(RemoveTrackingTargetTracker);

            UnityEngine.Debug.Log("DataCollector setup");
        }


        public void SetupEyeTrackingTargetsInScene(List<string> participantsList, EyeTrackingTargetScene[] eyeTrackingTargets) 
        {
            if (eyeTrackingTargets == null) return;
            EyeTrackingTargetsInScene = eyeTrackingTargets;
            foreach (var target in eyeTrackingTargets) 
            {
                if(target.Owner == Owner.None) { continue; }
                int index = ((int)target.Owner) - 1;
                if (index >= participantsList.Count) { continue; }
                target.TrackingName = participantsList[index] + "'s " + target.TrackingName;
            }
        }


        private void AddTrackingTarget(NetworkAvatar avatar)
        {
            for (int i = 0; i < TrackableAvatars.Length; ++i)
            {
                if (TrackableAvatars[i].identifier == avatar.Username)
                {
                    TrackableAvatars[i].tracker = avatar.AvatarDataTracker;
                }
            }    
            UnityEngine.Debug.Log("Added trackable network avatar");
        }


        private void RemoveTrackingTargetTracker(NetworkAvatar avatar) 
        {
            for (int i = 0; i < TrackableAvatars.Length; ++i)
            {
                if (TrackableAvatars[i].identifier == avatar.Username)
                {
                    TrackableAvatars[i].tracker = null;
                }
            }
        }


        public void StartDataCollecting()
        {
            NetworkManager.OnAfterAllFixedNetworkUpdates.AddListener(CollectData);
        }


        public void StopDataCollecting()
        {
            NetworkManager.OnAfterAllFixedNetworkUpdates.RemoveListener(CollectData);
            NetworkManager.OnNetworkAvatarSetupFinished.RemoveListener(AddTrackingTarget);
            NetworkManager.OnNetworkAvatarDespawned.RemoveListener(RemoveTrackingTargetTracker);
        }


        private void CollectData() 
        {
            for (int i = 0; i < TrackableAvatars.Length; ++i)
            {
                TrackableAvatars[i].tracker?.GetTrackingData(TrackingData[i]);
            }
            Logger.LogTrackingData(TrackingData);
        }

        private void OnDestroy()
        {
            //  Logger.StopExperimentLogging();
            //  Logger.StopLogging();
        }
    }
}