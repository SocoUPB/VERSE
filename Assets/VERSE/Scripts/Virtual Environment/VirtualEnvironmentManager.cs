using System.Collections.Generic;
using System.IO;
using System.Linq;
using Fusion;
using UnityEditor;
#if UNITY_EDITOR
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
#endif
using UnityEngine;
using VERSE;


public interface IVirtualEnvironmentManager
{
    public VirtualEnvironmentController[] Controllers { get; }
    public Transform[] Spawnpoints { get; }
    public Transform[] CameraPositions { get; }
    public Camera[] Cameras { get; }
    public EyeTrackingTargetScene[] EyeTrackingTargets { get; }

    public void SetupEnvironment(List<ICustomEnvironmentSettings> environmentSettings);
}


public class VirtualEnvironmentManager : MonoBehaviour, IVirtualEnvironmentManager
{
    //Properties for metadata generation
    [field: SerializeField, Header("Environment Data")]
    public EnvironmentType EnvironmentType { get; private set; }

    [field: SerializeField, TextArea(3, 5)]
    public string EnvironmentDescription { get; private set; }

    [field: SerializeField]
    public int MinNumberOfParticipants { get; private set; }

    [field: SerializeField]
    public int MaxNumberOfParticipants { get; private set; }


    [field: SerializeField, Tooltip("Environments are sorted by this string/number in the researcher menu environment dropdown.")]
    public string DropdownOrderInMenu { get; private set; }

    [field: SerializeField]
    public AvatarControllerType AvatarControllerTypes { get; private set; }  


    //public Image[] EnvironmentScreenshots { get; private set; } // if one wants to add manual images


    //These do not have to be set for an environment



    //These have to be set for an environment.
    [field: SerializeField, Header("Environment References")]
    public Camera PrimaryCamera { get; private set; }

    [field: SerializeField]
    public Camera SecondaryCamera { get; private set; }

    [field: SerializeField]
    public Transform[] CameraPositions { get; private set; } //Unsure if they really need to be (comment line 20). Kommt drauf an wie wir es festlegen und dann auch auf die Nutzung im Code.

    [field: SerializeField]
    public Transform[] Spawnpoints { get; private set; }

    //These do not have to be set for an environment
    [field: SerializeField]
    public CustomSettingsTabBehaviour[] Tabs { get; private set; }

    [field: SerializeField]
    public VirtualEnvironmentController[] Controllers { get; private set; }

    [field: SerializeField]
    public EyeTrackingTargetScene[] EyeTrackingTargets { get; private set; }




    //Non-serialized properties
    public Camera[] Cameras { get => new Camera[] { PrimaryCamera, SecondaryCamera }; }

    private void Start()
    {
        if (Spawnpoints.Length == 0) Debug.LogWarning("Environment has no spawn point");
        if (PrimaryCamera == null) Debug.LogWarning("Primary camera is null");
        if (SecondaryCamera == null) Debug.LogWarning("Secondary camera is null");
        if (CameraPositions.Length == 0) Debug.LogWarning("Environment has no camera position");
    }


    public void SetupEnvironment(List<ICustomEnvironmentSettings> environmentSettings) 
    {
        //Why this matching? 1. Not every controller might need/has settings 2. Without it another list of references of controllers that have settings would be needed
        //3. This list would be need to be kept in the same order as the settings tabs  
        foreach (var controller in Controllers) 
        { 
            bool customSettingsFound = false;
            foreach (var customSettings in environmentSettings)
            {
                if (controller.GetType() == (customSettings.EnvironmentControllerType))
                {
                    controller.Setup(customSettings);
                    customSettingsFound = true;
                }
            }
            if (!customSettingsFound) controller.Setup(null);
        }
    }



#if UNITY_EDITOR
    #region Metadata
    [ContextMenu("GenerateMetadata")]
    private void GenerateEnvironmentMetadata() 
    {
        string metadataFolder = gameObject.scene.path.Substring(0, gameObject.scene.path.LastIndexOf(".unity")) + "/Metadata/";
        string metadataPath = metadataFolder + gameObject.scene.name + " Metadata.asset";

        if (!Directory.Exists(metadataFolder)) Directory.CreateDirectory(metadataFolder); 

        //Creating or loading scriptable object
        EnvironmentMetadata metadata = AssetDatabase.LoadAssetAtPath<EnvironmentMetadata>(metadataPath);
        if (metadata == null)
        {
            metadata = ScriptableObject.CreateInstance<EnvironmentMetadata>();
            AssetDatabase.CreateAsset(metadata, metadataPath);
        }
        
        //Check values
        if (AvatarControllerTypes == 0) { Debug.LogError("Select an avatar controller type that this environment supports"); }

        //Setting metadata
        metadata.EnvironmentPath = gameObject.scene.path;
        metadata.Name = gameObject.scene.name;
        metadata.Description = EnvironmentDescription;
        metadata.MinParticipants = MinNumberOfParticipants;
        metadata.MaxParticipants = MaxNumberOfParticipants;
        metadata.DropdownOrder = DropdownOrderInMenu;
        metadata.AvatarControllerTypes = AvatarControllerTypes;
        metadata.SpawnPoints = Spawnpoints.Length;

        metadata.EnvironmentComponentDescriptions = new List<ComponentDescription>();
        foreach (var controller in Controllers) 
        {
            metadata.EnvironmentComponentDescriptions.Add(new ComponentDescription() { Name = controller.Name, Description = controller.Description });
        }
        Debug.Log(metadata.EnvironmentComponentDescriptions.Count);
        GenerateEnvironmentScreenshots(metadata);
        GenerateUserInterfacePrefabs(metadata, metadataFolder);

        EditorUtility.SetDirty(metadata);
        AssetDatabase.SaveAssetIfDirty(metadata);

        //Addressables (making metadata to addressables and setting them up)
        AddressableAssetSettings addressablesSettings = AddressableAssetSettingsDefaultObject.GetSettings(false);
        AddressableAssetGroup metadataGroup = addressablesSettings.FindGroup("Environment Metadata");

        AddressableAssetEntry addressablesEntryMetadata = addressablesSettings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(metadataPath), metadataGroup);
        addressablesEntryMetadata.address = metadataPath;

        string addressablesLabel = "Dyadic Environment Metadata";
        switch (EnvironmentType) 
        {
            case EnvironmentType.Dyadic:
                addressablesLabel = "Dyadic Environment Metadata";
                break;

            case EnvironmentType.TrustGame:
                addressablesLabel = "Trust Game Environment Metadata";
                break;

            case EnvironmentType.VREX:
                addressablesLabel = "VREX Environment Metadata";
                break;

            case EnvironmentType.Development:
                addressablesLabel = "Development Environment Metadata";

                break;
        }
        addressablesEntryMetadata.SetLabel(addressablesLabel, true);

        //Can't use addressable scenes anymore bc of photon fusion (despite it saying they support it) - networked unloading of a scene does not work with them in shared mode at least
        //AddressableAssetGroup environmentGroup = addressablesSettings.FindGroup("Environment");
        //AddressableAssetEntry addressablesEntryEnvironment = addressablesSettings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(gameObject.scene.path), environmentGroup);
        //addressablesEntryEnvironment.address = gameObject.scene.path;
        //addressablesEntryEnvironment.SetLabel("Environment", true);

        // Scene list update
        List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
        bool alreadyInBuildSettings = false;
        foreach (var scene in scenes) 
        {
            if (scene.path == gameObject.scene.path)
            {
                scene.enabled = true;
                alreadyInBuildSettings = true;
                break;
            }
        }
        if (!alreadyInBuildSettings) { scenes.Add(new EditorBuildSettingsScene(gameObject.scene.path, true)); }

        EditorBuildSettings.scenes = scenes.ToArray();
    }


    private void GenerateUserInterfacePrefabs(EnvironmentMetadata metadata, string metadataFolderPath)
    {
        string uniqueTabFolderPath = metadataFolderPath + "UI/";
        if (!Directory.Exists(uniqueTabFolderPath)) { Directory.CreateDirectory(uniqueTabFolderPath); }
        string tabFolderPath = "Assets/VERSE/Prefabs/UI/Environment UI/";
        if (!Directory.Exists(tabFolderPath)) { Directory.CreateDirectory(tabFolderPath); }

        metadata.CustomTabAddresses.Clear();

        AddressableAssetSettings addressablesSettings = AddressableAssetSettingsDefaultObject.GetSettings(false);
        AddressableAssetGroup addressablesAssetGroup = addressablesSettings.FindGroup("Environment UI");

        foreach (CustomSettingsTabBehaviour tab in Tabs) 
        {
            string prefabPath = (tab.UniqueTab ? uniqueTabFolderPath : tabFolderPath) + tab.TabName + ".prefab";
            tab.gameObject.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(tab.gameObject, prefabPath);

            AddressableAssetEntry addressablesEntryEnvironment = addressablesSettings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(prefabPath), addressablesAssetGroup);
            addressablesEntryEnvironment.address =  prefabPath;
            addressablesEntryEnvironment.SetLabel("Environment UI", true);

            metadata.CustomTabAddresses.Add(prefabPath);
            tab.gameObject.SetActive(true);
        }
    }


    private void GenerateEnvironmentScreenshots(EnvironmentMetadata metadata) 
    {
        int width = 1920;//1280;
        int height = 1080;//720;
        
        foreach (Texture2D texture in metadata.EnvironmentScreenshots) 
        { 
            if (texture != null) Object.DestroyImmediate(texture, true);
        }
        metadata.EnvironmentScreenshots.Clear();


        RenderTexture renderTexture = RenderTexture.GetTemporary(width, height);
        RenderTexture.active = renderTexture;
        PrimaryCamera.targetTexture = renderTexture;

        for (int i = 0; i < CameraPositions.Length; ++i)
        {
            PrimaryCamera.transform.position = CameraPositions[i].position;
            PrimaryCamera.transform.rotation = CameraPositions[i].rotation;
            PrimaryCamera.Render();

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Compress(true);
            texture.Apply(false, true);
            metadata.EnvironmentScreenshots.Add(texture);
            AssetDatabase.AddObjectToAsset(texture, metadata);
        }
        AssetDatabase.Refresh();
    }
    #endregion
#endif
}



public abstract class VirtualEnvironmentController : NetworkBehaviour
{
    [field:SerializeField]
    public GameObject ControlPanel { get; set; }

    [field: SerializeField]
    public string Name { get; protected set; }

    [field: SerializeField, TextArea(4, 5)]
    public string Description { get; protected set; }

    public abstract void Setup(ICustomEnvironmentSettings? environmentSettings);
}

public enum EnvironmentType 
{ 
    Dyadic,
    TrustGame,
    VREX,
    Development,
}


