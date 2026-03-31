using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Management;
using System;
using Fusion;
using System.Threading.Tasks;
using System.Linq;

namespace VERSE
{
    public enum ExperimentState 
    { 
        Login,
        Setup, // some logic depends on > setup checks if you add more after setup change the checks
        Initialized,
        Running,
    }

    [Serializable]
    public struct ActorSettings
    {
        public readonly string ActorName { get; init; }

        public readonly string AvatarURL { get; init; }

        public readonly string DefaultAvatar { get; init; }

        public readonly int Spawn {  get; init; }

        public readonly AvatarControllerType AvatarController { get ; init; }
    }




    [Serializable]
    public struct ExperimentSettings 
    {
        public readonly string Researcher { get; init; }

        public readonly List<string> Participants { get; init; }

        public readonly List<ActorSettings> ActorSettings { get; init; }

        public string EnvironmentType { get; init; }
        public readonly string Environment { get; init; } 

        public readonly List<ICustomEnvironmentSettings> EnvironmentSettings { get; init; }
    }



    public class ExperimentManager : MonoBehaviour
    {
        [field: SerializeField]
        private UserInterfaceManager UserInterfaceManager { get; set; }

        [field: SerializeField]
        private NetworkManager NetworkManager { get; set; }

        [field: SerializeField]
        public XRManager XRManager { get; private set; }

        [field: SerializeField]
        public DataCollector DataCollector { get; private set; }

        public static ExperimentSettings? ExperimentSettings { get; private set; } = null;

        public static ExperimentState ExperimentState { get; private set; }




        public async Task<ConnectionResult> StartSession(string username, ClientType clientType, string sessioncode, ServerRegion serverRegion)
        {
            ConnectionResult result = await NetworkManager.StartSession(username, clientType, sessioncode, serverRegion);

            if (result == ConnectionResult.Connected)
            {
                ExperimentState = ExperimentState.Setup;
            }

            return result;
        }



        /// <summary>
        /// This method performs an example action.
        /// </summary>
        /// <param name="settings"> Struct that holds </param>
        /// <returns> This is the description of the return value</returns>
        public async void IntializeExperimentResearcher(ExperimentSettings settings)
        {
            ExperimentState = ExperimentState.Initialized;

            Logger.LogDebug("Intializing Experiment");
            ExperimentSettings = settings;

            //Setup experiment logging, data collecting, network manager
            Logger.InitializeExperimentLogging(settings);
            DataCollector.SetupDataCollector(settings);
            NetworkManager.SetupForExperiment(settings);


            //RPC Calls (RPC_StartExperiment)
            for (int i = 0; i < settings.Participants.Count; ++i)
            {
                NetworkClientInterface client = NetworkManager.GetNetworkClientInterface(settings.Participants[i]);
                client.RPC_InitializeExperimentParticipant(settings.ActorSettings[i].AvatarURL, settings.ActorSettings[i].DefaultAvatar, 
                                                      settings.ActorSettings[i].AvatarController, settings.ActorSettings[i].Spawn);
            }

            //Load Scene
            var VirtualEnvironmentManager = await NetworkManager.LoadScene(settings.Environment);
            VirtualEnvironmentManager.SetupEnvironment(settings.EnvironmentSettings);
            

            //Do everything that needs the virtual environment controller here:

            // Save references to EyeTrackingTargets in scene in DataCollector and set their names.
            DataCollector.SetupEyeTrackingTargetsInScene(settings.Participants, VirtualEnvironmentManager.EyeTrackingTargets);

            // Change to Researcher View
            UserInterfaceManager.LoadResearcherView(settings, VirtualEnvironmentManager);
        }



        public void StartExperimentResearcher()
        {
            ExperimentState = ExperimentState.Running;

            foreach (NetworkClientInterface networkClientInterface in NetworkManager.GetNetworkClientInterfaces()) 
            { 
                if (networkClientInterface.ClientType == ClientType.Participant) 
                {
                    networkClientInterface.RPC_StartExperimentParticipant();
                }
            }

            DataCollector.StartDataCollecting();
        }



        public IEnumerator InitializeExperimentParticipant(string username, string avatarURL, string fallbackAvatar, AvatarControllerType controllerType, int spawnIndex)
        {
            ExperimentState = ExperimentState.Initialized;
            yield return new WaitWhile(() => NetworkManager.SceneLoaded == false);

            Task unloadSceneTask = SceneManager.UnloadScene();
            yield return new WaitWhile(() => unloadSceneTask.IsCompleted == false); //Unload locally loaded scene, unloaded after network scene is loaded possible bc different position in space.

            yield return StartVRParticipant(controllerType, spawnIndex);
            Debug.Log(controllerType);
            NetworkManager.SpawnNetworkAvatar(avatarURL, fallbackAvatar, username);
            if (!NetworkManager.OfflineMode) UserInterfaceManager.Canvas.gameObject.SetActive(false);
        }


        public void StartExperimentParticipant() 
        {
            ExperimentState = ExperimentState.Running;
        }



        public IEnumerator StartVRParticipant(AvatarControllerType controllerType, int spawnIndex)
        {
            yield return XRManager.StartXR();
            yield return new WaitForSeconds(1f);
            var VirtualEnvironmentManager = GameObject.Find("VirtualEnvironmentManager").GetComponent<VirtualEnvironmentManager>();
            yield return XRManager.SpawnAvatarController(controllerType, VirtualEnvironmentManager.Spawnpoints[spawnIndex]);
        }



        public async void StopExperimentResearcher()
        {
            ExperimentState = ExperimentState.Login;

            //Stop logging and data tracking
            DataCollector.StopDataCollecting();
            Logger.StopExperimentLogging();
            // stop tracking here


            //Disconnect clients
            foreach (NetworkClientInterface networkClientInterface in NetworkManager.GetNetworkClientInterfaces())
            {
                if (networkClientInterface.ClientType == ClientType.Participant)
                {
                    networkClientInterface.RPC_StopExperimentParticipant();
                }
            }

            //Disconnect self
            await NetworkManager.UnloadScene();


            NetworkManager.DisconnectFromSession(WaitForRPCsToSend: true);
        }


        public void StopExperimentParticipant()
        {
            ExperimentState = ExperimentState.Login;
            NetworkManager.DisconnectFromSession(WaitForRPCsToSend: false);
            XRManager.StopXR();
            UserInterfaceManager.StopExperimentParticipant();
        }



        public void DisconnectFromSetup()
        {
            NetworkManager.DisconnectFromSession(WaitForRPCsToSend: false);
            ExperimentState = ExperimentState.Login;
        }
    }
}
    
