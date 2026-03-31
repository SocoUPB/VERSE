
#if UNITY_EDITOR
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets;

#endif
using UnityEditor;
using UnityEngine;
using static RootMotion.FinalIK.InteractionTrigger;
using System.IO;
using Oculus.Platform;
using UnityEngine.AddressableAssets;

public class AvatarScreenshots : MonoBehaviour
{
    [field: SerializeField]
    private Camera MainCamera;

    [field: SerializeField]
    private GameObject[] Avatars;

#if UNITY_EDITOR
    [ContextMenu("Generate Avatar Screenshots")]
    private void GenerateEnvironmentMetadata()
    {
        int width = 1024;//1280;
        int height = 1024;//720;

        RenderTexture renderTexture = RenderTexture.GetTemporary(width, height);
        RenderTexture.active = renderTexture;
        MainCamera.targetTexture = renderTexture;

        string path = "Assets/VERSE/Prefabs/RPM/";

        AddressableAssetSettings addressablesSettings = AddressableAssetSettingsDefaultObject.GetSettings(false);
        AddressableAssetGroup addressablesAssetGroup = addressablesSettings.FindGroup("RPM Screenshots");


        foreach (var item in Avatars)
        {
            item.SetActive(false);    
        }

        for (int i = 0; i < Avatars.Length; i++)
        {
            Avatars[i].SetActive(true);
            MainCamera.Render();
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, true);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply(true, false);
            string screenshotName = path + (i + 1).ToString("D3") + " Screenshot.png";
            File.WriteAllBytes(screenshotName, texture.EncodeToPNG());
            
            AssetDatabase.Refresh();
            Avatars[i].SetActive(false);

            AddressableAssetEntry screenshotEntry = addressablesSettings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(screenshotName), addressablesAssetGroup);
            screenshotEntry.address = screenshotName;
            screenshotEntry.SetLabel("RPM Screenshots", true);
        }
    }
#endif
}
