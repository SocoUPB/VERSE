using UnityEngine;
using ReadyPlayerMe.Core;
using Meta.WitAi;
using System;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.InputSystem;
using RootMotion.Demos;
using Unity.VisualScripting;
using UnityEngine.Events;

namespace VERSE
{
    public static class AvatarLoader
    {
        public static void LoadAvatar(string username, string avatarUrl, string fallbackAvatar, Action<bool, SkinnedMeshRenderer> setupNetworkAvatar)
        {
            if (string.IsNullOrWhiteSpace(avatarUrl))
            {
                Logger.LogDebug("No avatar url given to load avatar from, falling back to in ui selected avatar");
                LoadDefaultAvatar(username, fallbackAvatar, setupNetworkAvatar);
                return;
            }

            AvatarObjectLoader avatarLoader = new AvatarObjectLoader();

            avatarLoader.OnCompleted += (_, args) => { ProcessAvatar(args, setupNetworkAvatar); Logger.LogDebug("Successfully loaded avatar"); };
            avatarLoader.OnFailed += (_, args)    => { LoadDefaultAvatar(username, fallbackAvatar, setupNetworkAvatar); Logger.LogDebug("Loading avatar failed, falling back to in ui selected avatar"); };
          
            avatarLoader.LoadAvatar(avatarUrl);
        }


        private static async void LoadDefaultAvatar(string username, string fallbackAvatar, Action<bool, SkinnedMeshRenderer> setupNetworkAvatar)
        {
            AsyncOperationHandle<GameObject> loadOperation = Addressables.LoadAssetAsync<GameObject>(fallbackAvatar);
            GameObject avatar = await loadOperation.Task;
            ProcessAvatar(avatar, setupNetworkAvatar);

            // Self removing lambda so there is no need to hold a reference to the load operation and the lambda is called only once for every avatar despawn
            UnityAction<NetworkAvatar> UnloadDefaultAvatarOnDespawn = null;
            UnloadDefaultAvatarOnDespawn = (networkAvatar) =>
            {
                if (networkAvatar.Username == username) Addressables.Release(loadOperation);
                NetworkManager.OnNetworkAvatarDespawned.RemoveListener(UnloadDefaultAvatarOnDespawn);
            };
            NetworkManager.OnNetworkAvatarDespawned.AddListener(UnloadDefaultAvatarOnDespawn);
        }


        private static void ProcessAvatar(CompletionEventArgs args, Action<bool,SkinnedMeshRenderer> setupNetworkAvatar) 
        {
            args.Avatar.SetActive(false);

            /*AvatarAnimationHelper.SetupAnimator(args.Metadata, networkAvatar.AvatarData.gameObject);*/ // do we need to do this when downloading, should be tested? 

            bool male = args.Metadata.OutfitGender == OutfitGender.Masculine || args.Metadata.OutfitGender == OutfitGender.None ? true : false;
            SkinnedMeshRenderer skinnedMeshRenderer = args.Avatar.GetComponentInChildren<SkinnedMeshRenderer>();
            setupNetworkAvatar(male, skinnedMeshRenderer);

            args.Avatar.DestroySafely();
        }


        private static void ProcessAvatar(GameObject avatar, Action<bool, SkinnedMeshRenderer> setupNetworkAvatar) 
        {
            avatar.SetActive(false);
            SkinnedMeshRenderer skinnedMeshRenderer = avatar.GetComponentInChildren<SkinnedMeshRenderer>();
            AvatarMetadata metadata = avatar.GetComponent<ReadyPlayerMe.Core.AvatarData>().AvatarMetadata;
            bool male = metadata.OutfitGender == OutfitGender.Masculine || metadata.OutfitGender == OutfitGender.None ? true : false;
            setupNetworkAvatar(male, skinnedMeshRenderer);
        }
    }
}