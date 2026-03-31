using Fusion;
using Fusion.Photon.Realtime;
using Meta.WitAi;
using Photon.Voice.Fusion;
using Photon.Voice.Unity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace VERSE {

    /// <summary>
    /// Handles following parts of the networking:
    /// -creating the network connection with photon fusion (creating network runner) and disconnecting from it
    /// -dealing with photon fusion events and providing static outside-facing network events for other parts of the program
    /// -holding references for important networked components e.g. <see cref="NetworkClientInterface"/>) 
    /// -spawning of prefabs that are networked and inherit from <see cref="NetworkBehaviour"/>
    /// </summary>    
    public class NetworkManager : MonoBehaviour
    {
        [field: SerializeField]
        private ExperimentManager ExperimentManager { get; set; }


        //Prefabs
        [field: SerializeField]
        private GameObject NetworkRunnerPrefab { get; set; }

        [field: SerializeField]
        private GameObject NetworkClientInterfacePrefab { get; set; }

        [field: SerializeField]
        private GameObject NetworkAvatarPrefab {  get; set; }

        [field: SerializeField]
        private GameObject NetworkResearcherVoicePrefab { get; set; }

        [field: SerializeField]
        private GameObject NetworkParticipantVoicePrefab { get; set; }


        //Fusion
        private NetworkRunner NetworkRunner { get; set; }

        private NetworkEvents NetworkEvents { get; set; }

        private FusionVoiceClient NetworkVoiceClient { get; set; }

        private INetworkSceneManager NetworkSceneManager { get; set; }

        private int NetworkSceneIndex { get; set; }


        //Normal fields
        public bool SceneLoaded
        {
            get => NetworkRunner.TryGetSceneInfo(out var sceneInfo) && sceneInfo.SceneCount > 0 && sceneInfo.Scenes[0].IsValid;
        }
     
        private int ParticipantsInExperiment { get; set; }
        private int NetworkAvatarSetupsFinished { get; set; }


        public NetworkClientInterface LocalNetworkClientInterface { get; set; }//{ get => GetNetworkClientInterface(NetworkSessionInfo.Username); }

       // public NetworkVoice LocalNetworkVoice { get; set; }

        //Static fields
        //public static bool OnlineMode { get; private set; }
        public static bool OfflineMode { get; private set; }

        private static List<NetworkClientInterface> NetworkClientInterfaces { get; } = new List<NetworkClientInterface>();


        //Public static network events
        public static UnityEvent<NetworkClientInterface> OnNetworkClientInterfaceSpawned { get; } = new UnityEvent<NetworkClientInterface>();

        public static UnityEvent<NetworkClientInterface> OnNetworkClientInterfaceDespawned { get; } = new UnityEvent<NetworkClientInterface>();

        public static UnityEvent<NetworkAvatar> OnNetworkAvatarSetupFinished { get; } = new UnityEvent<NetworkAvatar>();

        public static UnityEvent<NetworkAvatar> OnNetworkAvatarDespawned { get; } = new UnityEvent<NetworkAvatar>();

        public static UnityEvent OnAllNetworkAvatarSetupsFinished { get; } = new UnityEvent();

        public static UnityEvent OnBeforeAllFixedNetworkUpdates { get; } = new UnityEvent();
        public static UnityEvent OnAfterAllFixedNetworkUpdates { get; } = new UnityEvent();



        private void Awake()
        {
            // These are in Awake() as other scripts might subscribe to them in Start() and directly after receiving them poll GetNetworClientInterfaces() (do not subscribe to these in Awake() in other scripts) 
            OnNetworkClientInterfaceSpawned.AddListener(AddNetworkClientInterface);
            OnNetworkClientInterfaceDespawned.AddListener(RemoveNetworkClientInterface);
        }

        void Start()
        {
            OnNetworkAvatarSetupFinished.AddListener((NetworkAvatar) =>
            {
                ++NetworkAvatarSetupsFinished;
                if (NetworkAvatarSetupsFinished == ParticipantsInExperiment) OnAllNetworkAvatarSetupsFinished.Invoke();
            });
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        public void SetupForExperiment(ExperimentSettings settings)
        {
            NetworkAvatarSetupsFinished = 0;
            ParticipantsInExperiment = settings.Participants.Count;
        }


        /// <summary>
        /// Creates a new network runner object and sets it as the current one 
        /// </summary>
        private void CreateNewNetworkComponents() 
        {
            GameObject networkComponents = Instantiate(NetworkRunnerPrefab);
            NetworkRunner = networkComponents.GetComponent<NetworkRunner>();
            NetworkEvents = networkComponents.GetComponent<NetworkEvents>();
            NetworkVoiceClient = networkComponents.GetComponent<FusionVoiceClient>();
            NetworkSceneManager = networkComponents.GetComponent<INetworkSceneManager>();
        }



        private FusionAppSettings BuildCustomAppSetting(string region, string customAppID = null, string appVersion = "1.0.0")
        {
            var appSettings = PhotonAppSettings.Global.AppSettings.GetCopy();

            appSettings.UseNameServer = true;
            appSettings.AppVersion = appVersion;
            if (string.IsNullOrEmpty(customAppID) == false) { appSettings.AppIdFusion = customAppID; }
            if (string.IsNullOrEmpty(region) == false) { appSettings.FixedRegion = region.ToLower(); }

            return appSettings;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessioncode"></param>
        /// <param name="serverRegion"></param>
        /// <returns></returns>
        public async Task<ConnectionResult> StartSession(string username, ClientType clientType, string sessioncode, ServerRegion serverRegion, bool reconnect = false)
        {
            CreateNewNetworkComponents();

            OfflineMode = clientType == ClientType.Hybrid ? true : false; 

            StartGameResult result = await NetworkRunner.StartGame(new StartGameArgs()
            {
                CustomPhotonAppSettings = BuildCustomAppSetting(serverRegion == ServerRegion.Default ? "" : serverRegion.ToString()),
                GameMode = clientType == ClientType.Hybrid ? GameMode.Single : GameMode.Shared,
                SessionName = sessioncode,
                SceneManager = NetworkSceneManager,
            });

            
            if (result.Ok)
            {
                ConnectionResult connectionResult = await IsConnectionAllowed(username, clientType);
                if (connectionResult != ConnectionResult.Connected)
                {
                    DisconnectFromSession(true);
                    return connectionResult;
                }

                // Change master client to researcher so they can spawn scene
                if (clientType != ClientType.Researcher && NetworkRunner.IsSharedModeMasterClient)
                {
                    OnNetworkClientInterfaceSpawned.AddListener((networkClient) =>
                    {
                        if (networkClient.ClientType == ClientType.Researcher) NetworkRunner.SetMasterClient(networkClient.Object.StateAuthority);
                    });
                }

                SpawnNetworkClientInterface(username, clientType);
                SpawnNetworkVoice(clientType);

                return ConnectionResult.Connected;
            }
            else 
            {
                return ConnectionResult.CouldNotConnect;
            }
        }



        public async Task<ConnectionResult> IsConnectionAllowed(string username, ClientType clientType)
        {
            if (NetworkRunner.IsSharedModeMasterClient) return ConnectionResult.Connected;

            while (NetworkClientInterfaces.Count + 1 < NetworkRunner.SessionInfo.PlayerCount)
            { 
                await Task.Yield();
            }

            foreach (var networkClient in NetworkClientInterfaces)
            {
                if (networkClient.Username == username) return ConnectionResult.UsernameNotUnique;
                if (networkClient.ClientType == clientType && clientType == ClientType.Researcher) return ConnectionResult.ResearcherAlreadyConnected;
            }

            return ConnectionResult.Connected;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="WaitForRPCsToSend"></param>
        public async void DisconnectFromSession(bool WaitForRPCsToSend)
        {
            // If the network runner shutdown arrives at the photon server before previous RPCs are processed on it, they might not be sent (at least that seems to be the case, it might also be possible 
            // that the RPCs are just not sent from a client to the server if the runner shutdown is called shortly after the RPCs, but the RPCInfo, when testing, indicates that the RPCs are sent, 
            // so the first thing should be what is happening.
            // This is bad because it means that when stopping an experiment, the RPC for that might not be sent => experiment does not stop for participant. 
            if (WaitForRPCsToSend)
            {
                var shutdownTick = NetworkRunner.Tick + 1;
                // if any errors when testing: var shutdownTick = NetworkRunner.Tick + 1; // it needs to be +1 as the shutdown and the rpc might arrive at the same tick (this seems to be a reasonable assumption following testing)
                while (NetworkRunner.LatestServerTick < shutdownTick)
                {
                    await Task.Yield();
                }
            }
            await NetworkRunner.Shutdown();
        }


        public async Task<IVirtualEnvironmentManager> LoadScene(string address) 
        {
            LoadSceneParameters parameters = new LoadSceneParameters(
                LoadSceneMode.Additive,
                LocalPhysicsMode.None
            );

            NetworkSceneIndex = SceneUtility.GetBuildIndexByScenePath(address);
          
            await NetworkRunner.LoadScene(SceneRef.FromIndex(NetworkSceneIndex), parameters);
          
            return GameObject.Find("VirtualEnvironmentManager").GetComponent<VirtualEnvironmentManager>();
        }


        public async Task UnloadScene() 
        {
            await NetworkRunner.UnloadScene(SceneRef.FromIndex(NetworkSceneIndex));
        }


        public void AddAndLinkRecorderSpeaker(Recorder recorder, object recorderUserData, Photon.Voice.Unity.Speaker speaker) 
        {
            NetworkVoiceClient.AddRecorder(recorder);
            NetworkVoiceClient.AddSpeaker(speaker, recorder.UserData);
        }


        public void SetVoiceGroups(byte[] groupsToStopListeningTo, byte[] groupsToStartListeningTo) 
        {
            NetworkVoiceClient.Client.OpChangeGroups(groupsToStopListeningTo, groupsToStartListeningTo);
        }

        public void SpawnNetworkVoice(ClientType clientType) 
        { 
            if (clientType == ClientType.Researcher && Microphone.devices.Length != 0) 
            { /*LocalNetworkVoice =*/ NetworkRunner.Spawn(NetworkResearcherVoicePrefab, Vector3.zero, Quaternion.identity).GetComponent<NetworkVoice>(); }
            else { Logger.LogDebug("Could not create voice chat object for research no microphone connected to pc."); }
            if (clientType == ClientType.Participant && Microphone.devices.Length != 0)
            { /*LocalNetworkVoice =*/ NetworkRunner.Spawn(NetworkParticipantVoicePrefab, Vector3.zero, Quaternion.identity).GetComponent<NetworkVoice>(); }
            else { Logger.LogDebug("Could not create voice chat object for participant no microphone connected to pc."); }
        }


        public async void SpawnNetworkAvatar(string avatarURL, string defaultAvatar, string username)
        {
            while (NetworkRunner.IsSceneManagerBusy && NetworkRunner.TryGetSceneInfo(out var sceneInfo) && sceneInfo.SceneCount == 0) 
            {
                await Task.Yield();
            }
            NetworkRunner.Spawn(NetworkAvatarPrefab, Vector3.zero, Quaternion.identity, null, (runner, networkObject) =>
            {
                var networkAvatar = networkObject.GetComponent<NetworkAvatar>();
                networkAvatar.AvatarUrl = avatarURL;
                networkAvatar.Username = username;
                networkAvatar.DefaultAvatar = defaultAvatar;
            });
        }


   


        public void SpawnNetworkClientInterface(string username, ClientType clientType) 
        {
            LocalNetworkClientInterface = NetworkRunner.Spawn(NetworkClientInterfacePrefab, Vector3.zero, Quaternion.identity, null, (runner, networkObject) =>
            {
                NetworkClientInterface networkClientInterface = networkObject.GetComponent<NetworkClientInterface>();
                networkClientInterface.Username = username;
                networkClientInterface.ClientType = clientType;
            }).GetComponent<NetworkClientInterface>();
        }



        private void AddNetworkClientInterface(NetworkClientInterface networkClientInterface)
        {
            // When reconnecting it is possible that an old nci with the same username is still not despawned yet => remove it before adding the new nci with the same username.
            NetworkClientInterfaces.Remove(NetworkManager.GetNetworkClientInterface(networkClientInterface.Username));
            NetworkClientInterfaces.Add(networkClientInterface);
        }



        private void RemoveNetworkClientInterface(NetworkClientInterface networkClientInterface)
        {
            NetworkClientInterfaces.Remove(networkClientInterface);
        }



        public static NetworkClientInterface GetNetworkClientInterface(string username)
        {
            foreach (var networkClientInterface in NetworkClientInterfaces)
            {
                if (networkClientInterface.Username == username)
                {
                    return networkClientInterface;
                }
            }
            return null;
        }



        public static IReadOnlyList<NetworkClientInterface> GetNetworkClientInterfaces()
        {
            return (IReadOnlyList<NetworkClientInterface>)NetworkClientInterfaces;
        }
    }



    public enum ConnectionResult
    {
        Connected,
        CouldNotConnect,
        UsernameNotUnique,
        ResearcherAlreadyConnected,
    }
}