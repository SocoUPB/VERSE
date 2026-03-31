using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Management;



namespace VERSE 
{
    /// <summary>
    /// Manages everything around the XR plugin in Unity and the <see cref="SittingAvatarController"/>
    /// </summary>
    public class XRManager : MonoBehaviour
    {
        [field: SerializeField]
        private GameObject SittingAvatarControllerPrefab { get; set; }

        [field: SerializeField]
        private GameObject WalkingAvatarControllerPrefab { get; set; }

        private AvatarController AvatarController { get; set; }

        private bool XRInitialized { get; set; } = false;

        private bool ExperimentalTrackingRestart { get; set; } = false;

        private int MaxTrackingRestarts { get; set; } = 5;


        /// <summary>
        /// Starts XR subsystems and initializes them. If already running returns. 
        /// </summary>
        /// <returns>Is a coroutine thus returns IEnumerator</returns>
        public IEnumerator StartXR()
        {
            // If XR subsystems are already running break coroutine
            if (XRInitialized)
            {
                Debug.LogWarning("StartXR coroutine is called unnecessarily, subsytems are already running");
                yield break;
            }

            // No active loader => Initialize XR
            if (XRGeneralSettings.Instance.Manager.activeLoader == null) 
            {
                Logger.LogDebug("Initializing XR");

                // Active loader is not null anymore after this, the exception being that the initilisation failed
                yield return XRGeneralSettings.Instance.Manager.InitializeLoader();
            }

           

            // No active loader after intializing XR => error handling
            if (XRGeneralSettings.Instance.Manager.activeLoader == null)
            {
                Debug.LogError("Initializing XR Failed. Check Editor or Player log for details.");
                //Error handling - did only fail before when the HMD was not (correctly or at all) connected - afaik - so no idea what to do for the error handling except maybe a popup or something done through a callback
            }
            else
            {
                Logger.LogDebug("Starting XR subsystems");

                XRGeneralSettings.Instance.Manager.StartSubsystems();

                XRInitialized = true;
            }
        }



        /// <summary>
        /// Instantiates an avatar controller and destroys the old instance (if present)
        /// </summary>
        /// <param name="spawn">Spawn position as a transform</param>
        public IEnumerator SpawnAvatarController(AvatarControllerType controllerType, Transform spawn)
        {
            Camera.main.GetComponent<AudioListener>().enabled = false;
            // Can only spawn another avatar controller when the old one is destroyed, because of the OVRManager component on it, if that is not done a lot of stuff begins to break!
            DespawnAvatarController();

            GameObject AvatarControllerPrefab = null;

            if (controllerType.HasFlag(AvatarControllerType.Sitting)) { AvatarControllerPrefab = SittingAvatarControllerPrefab; Debug.Log("sitting controller gespawned"); }
            if (controllerType.HasFlag(AvatarControllerType.Walking)) { AvatarControllerPrefab = WalkingAvatarControllerPrefab; Debug.Log("walking controller gespawned"); }
            if (controllerType.HasFlag(AvatarControllerType.SomethingElseForTesting)) { throw new NotImplementedException("Testing avatar controller not implemented"); }

            Debug.Log(controllerType);

            AvatarController = Instantiate(AvatarControllerPrefab, spawn.position, spawn.rotation).GetComponent<AvatarController>();

            if (ExperimentalTrackingRestart) // just restarting until it works is not a good solution but the only working solution i have, interestingly, normally when restarting once it works
            { 
                bool hmdInitFinished = false;
                int currentTrackingRestart = 0;

                OVRManager.VrFocusAcquired += () => hmdInitFinished = true; // Could also take another event i guess? 

                while (!OVRPlugin.eyeTrackingEnabled || !OVRPlugin.faceTracking2Enabled) //|| OVRPlugin.GetHandTrackingEnabled()
                {
                    if (currentTrackingRestart >= MaxTrackingRestarts) break;
                    ++currentTrackingRestart;

                    DespawnAvatarController();
                    StopXR();

                    yield return StartXR();

                    AvatarController = Instantiate(AvatarControllerPrefab, spawn.position, spawn.rotation).GetComponent<AvatarController>();

                    yield return new WaitUntil(() => hmdInitFinished == true);
                    hmdInitFinished = false;
                }
            }
        }


        private void DespawnAvatarController() 
        {
            if (AvatarController != null)
            {
                DestroyImmediate(AvatarController.gameObject);
                AvatarController = null;
            }
        }


        public void StopXR()
        {
            Logger.LogDebug("Stopping XR subsystems");
            DespawnAvatarController();
            if((XRGeneralSettings.Instance.Manager.activeLoader != null)) 
            {
                XRGeneralSettings.Instance.Manager.StopSubsystems();
                XRGeneralSettings.Instance.Manager.DeinitializeLoader();
            }
            
            XRInitialized = false;
            Camera.main.GetComponent<AudioListener>().enabled = true;
        }


        private void OnDestroy()
        {
            if ((XRGeneralSettings.Instance.Manager.activeLoader != null))
            {
                XRGeneralSettings.Instance.Manager.StopSubsystems();
                XRGeneralSettings.Instance.Manager.DeinitializeLoader();
            }
        }
    }
}