using System.Collections;
using System.Collections.Generic;
using System.Transactions;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;
using System.Threading.Tasks;

namespace VERSE
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum Scene
    {
        VERSE = 0, // Scene with UI etc.
        WaitingRoom = 1,
        TestRoom = 2,
        EmptyRoom = 3,
        ManagerOffice = 4,
    }

    public class SceneManager : MonoBehaviour
    {
        private static SceneInstance? PreviousSceneInstance { get; set; } = null;

        public async static Task<IVirtualEnvironmentManager> LoadScene(string scene)
        {
            await UnloadScene();
            SceneInstance sceneInstance = await Addressables.LoadSceneAsync(scene, LoadSceneMode.Additive, true).Task;
            PreviousSceneInstance = sceneInstance;
            return GameObject.Find("VirtualEnvironmentManager").GetComponent<VirtualEnvironmentManager>();
        }


        public async static Task UnloadScene() 
        {
            if (PreviousSceneInstance.HasValue) 
            {
                await Addressables.UnloadSceneAsync(PreviousSceneInstance.Value, autoReleaseHandle: true).Task;
                PreviousSceneInstance = null;
            }
        }
    }
}