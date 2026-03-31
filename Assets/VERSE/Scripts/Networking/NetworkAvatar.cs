using Fusion;
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace VERSE
{
    public class NetworkAvatar : NetworkBehaviour, IAfterSpawned
    {
        // Networked Properties (set on spawned)
        [Networked, Capacity(32)]
        public string Username { get; set; }

        [Networked, Capacity(64)]
        public string AvatarUrl { get; set; }

        [Networked, Capacity(128)]
        public string DefaultAvatar { get; set; }

        [Networked, Capacity(53)]
        public NetworkArray<float> NetworkedBlendShapes => default;

       
        //Serialized Properties
        [field:SerializeField]
        public Transform CenterEyeForFollowView { get; private set; }

        [field: SerializeField]
        public NetworkAvatarData MaleAvatarData { get; private set; }

        [field: SerializeField]
        public NetworkAvatarData FemaleAvatarData { get; private set; }

        [field: SerializeField]
        public NetworkAvatarData AvatarData { get; private set; }
        
        [field: SerializeField]
        public AvatarDataTracker AvatarDataTracker { get; private set; }

        [field: SerializeField]
        private Material TransparentMaterialInvisibility { get; set; }

        [field: SerializeField]
        private Material TransparentMaterialBodyTracking { get; set; }


        //
        private NetworkManager NetworkManager { get; set; }

        //Only available if this client has the network authority over this network object
        private AvatarController AvatarController { get; set; }

        public NetworkVoice AvatarVoice { get; private set; }

        private Material OriginalAvatarMaterial { get; set; }

        private Material CurrentNonBodyTrackingVisualizedMaterial { get; set; }

        


        // Non networked state 
        private bool BodyTrackingVisualized { get; set; }

        private bool SetupFinished { get; set; } = false;

        public bool VisibleForOthers { get; set; } = false; //only for experiment manager bc of the material changes on the body tracking visualization


        
        public async void AfterSpawned()
        {
            if (HasStateAuthority)
            {
                AvatarController = FindFirstObjectByType<AvatarController>();
            }
            NetworkManager = FindFirstObjectByType<NetworkManager>();


            // Spawn order is only deterministic on the client that does directly (calls runner.spawn()) spawn the network objects thus need to wait for the nci to spawn as
            // the network avatar might spawn first on other clients and the reference is needed here (only really matters on reconnects bc both nci and avatar are spawned
            // directly after one another for the reconnecting client).
            // It might also happen that an old nci is still in the session and not destroyed yet with the same username, the state authority is checked
            while (NetworkManager.GetNetworkClientInterface(Username) == null || NetworkManager.GetNetworkClientInterface(Username).Object.StateAuthority != this.Object.StateAuthority)
            {
                await Task.Yield(); 
            }

            NetworkManager.GetNetworkClientInterface(Username).NetworkAvatar = this;
            AvatarVoice = NetworkManager.GetNetworkClientInterface(Username).NetworkVoice;
            AvatarLoader.LoadAvatar(Username, AvatarUrl, DefaultAvatar, SetupAvatar);
        }



        private void SetupAvatar(bool male, SkinnedMeshRenderer skinnedMeshRenderer) 
        {
            SetAvatarAndControllerData(male);

            //AvatarAnimationHelper.SetupAnimator(args.Metadata, networkAvatar.AvatarData.gameObject); // do we need to do this? 
            AvatarData.MeshRenderer.sharedMesh = skinnedMeshRenderer.sharedMesh;
            AvatarData.MeshRenderer.material = skinnedMeshRenderer.sharedMaterial;
            OriginalAvatarMaterial = AvatarData.MeshRenderer.material;

            AvatarData.MeshRenderer.enabled = false;

            if (NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Researcher) 
            {
                AvatarData.MeshRenderer.material = TransparentMaterialInvisibility;
                AvatarData.MeshRenderer.enabled = true;
            }
            
            CurrentNonBodyTrackingVisualizedMaterial = AvatarData.MeshRenderer.material;
            if (HasStateAuthority) { AvatarData.MeshRenderer.enabled = true;}

            NetworkManager.OnNetworkAvatarSetupFinished.Invoke(this);
            SetupFinished = true;

            if (NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Researcher && ExperimentManager.ExperimentState == ExperimentState.Running) 
            {
                Logger.LogEvent($"{Username} reconnected, avatar respanwed. Data tracking from this point on reflects the real participant movement again.");
            }
        }



        public void SetAvatarAndControllerData(bool male) 
        {
            if(male) 
            {
                if (HasStateAuthority) AvatarController.SetMale();
                AvatarData = MaleAvatarData;
                MaleAvatarData.gameObject.SetActive(true);
                FemaleAvatarData.gameObject.SetActive(false);
            }
            else
            {
                if (HasStateAuthority) AvatarController.SetFemale();
                AvatarData = FemaleAvatarData;
                FemaleAvatarData.gameObject.SetActive(true);
                MaleAvatarData.gameObject.SetActive(false);
            }
        }




        public void ChangeVisibility(bool visible) 
        {
            // Only need to make the network avatar invisible/transparent for the other participants not for participant controlling the network avatar
            if (!HasStateAuthority) 
            {
                AvatarData.MeshRenderer.enabled = visible;
            }
        }



        public void ChangeTransparency(bool transparent) 
        {
            //Do not change material if bodytracking visualization is currently enabled 
            if (!BodyTrackingVisualized)
            {
                AvatarData.MeshRenderer.material = transparent ? OriginalAvatarMaterial : TransparentMaterialInvisibility;
            }
            VisibleForOthers = transparent;
        }



        public void ChangeVoice(bool voice) 
        {
            AvatarVoice.TransmitEnabled = voice;
        }



        public void VisualizeEyeTracking(bool visualize) 
        {
            AvatarDataTracker.VisualizeEyeTracking(visualize, visualize);
        }



        public void VisualizeBodyTracking(bool visualize) 
        {
            AvatarData.MeshRenderer.material = visualize ? TransparentMaterialBodyTracking : VisibleForOthers ? OriginalAvatarMaterial : TransparentMaterialInvisibility;
            BodyTrackingVisualized = visualize;
            AvatarDataTracker.VisualizeBodyTracking(visualize);
        }



        public void Recenter() 
        {
            AvatarController.RecenterAvatar();
        }

        

        public override void Despawned(NetworkRunner runner, bool hasState) 
        {
            if (runner.IsConnectedToServer && NetworkManager.LocalNetworkClientInterface.ClientType == ClientType.Researcher && ExperimentManager.ExperimentState == ExperimentState.Running)
            {
                Logger.LogEvent($"{Username} disconnected, avatar despawned. Last received information from around {DateTime.Now - TimeSpan.FromMilliseconds((runner.Tick - this.Object.LastReceiveTick) * 32)}." +
                    $" Information in data tracking log might not display the real movement from this time point on until the avatar respawns.");
            }
            NetworkManager.OnNetworkAvatarDespawned.Invoke(this);
        }



        //Could be fixed update for better performance (less computation), but honestly doesn't really matter (except aliasing happens, see link below) and update makes it more responsive for the user
        void Update()
        {
            if (SetupFinished) 
            {
                if (this.HasStateAuthority) 
                {
                    //Write blendshape values into network array
                    for (int i = 0; i < AvatarController.AvatarData.MeshRenderer.sharedMesh.blendShapeCount; ++i)
                    {
                        NetworkedBlendShapes.Set(i, AvatarController.AvatarData.MeshRenderer.GetBlendShapeWeight(i));
                    }
                    //Copying transforms into this avatar from the avatar controller (networking is automatically done using fusions inbuilt network transform script)
                    for (int i = 0; i < AvatarData.Transforms.Length; ++i)
                    {
                       AvatarData.Transforms[i].position = AvatarController.AvatarData.Transforms[i].position;
                       AvatarData.Transforms[i].rotation = AvatarController.AvatarData.Transforms[i].rotation;
                    }
                    //Copying transforms for the eye position for the CenterEyeAnchor for the follow view functionality 
                    CenterEyeForFollowView.transform.position = AvatarController.CenterEye.transform.position;
                    CenterEyeForFollowView.transform.rotation = AvatarController.CenterEye.transform.rotation;
                }
                
                //Setting local blendshape values from network array
                if (AvatarData.MeshRenderer.sharedMesh.blendShapeCount == 53)
                {
                    for (int i = 0; i < 53; ++i)
                    {
                        AvatarData.MeshRenderer.SetBlendShapeWeight(i, NetworkedBlendShapes[i]);
                    }
                }
                if (AvatarData.MeshRenderer.sharedMesh.blendShapeCount == 52)
                {
                    for (int i = 0; i < 52; ++i)
                    {
                        AvatarData.MeshRenderer.SetBlendShapeWeight(i, NetworkedBlendShapes[i+1]);
                    }
                }
            }
        }
        //However, moving a controlled Object in Update() is not entirely compatible with the fixed simulation of Fusion.
        //Transform values are captured after FixedUpdateNetwork() and not after Update(), so any changes made in Update()
        //will not be captured until the next simulation (which will happen in a future Unity update). This can produce
        //micro hitching and/or lurching due to the aliasing between the captures and the arbitrary deltaTime based movement in Update().
        //https://doc.photonengine.com/fusion/current/concepts-and-patterns/networked-controller-code  <- if that ever happens
    }
}