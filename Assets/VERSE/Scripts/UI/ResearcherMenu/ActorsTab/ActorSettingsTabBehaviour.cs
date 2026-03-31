using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.UI;
using VERSE;


public class ActorSettingsTabBehaviour : MonoBehaviour
{
    [field: SerializeField]
    public TMP_Text Header { get; set; }

    [field: SerializeField]
    private TMP_Dropdown AvatarTypeDropdown { get; set; }

    [field: SerializeField]
    private TMP_Dropdown AvatarDropdown { get; set; }

    [field: SerializeField]
    private TMP_InputField AvatarURLInput { get; set; }

    [field: SerializeField]
    private TMP_Dropdown AvatarControllerDropdown { get; set; }

    [field: SerializeField]
    private TMP_Dropdown SpawnDropdown { get; set; }

    [field: SerializeField]
    private RawImage AvatarPreview { get; set; }

    [field: SerializeField]
    private Texture2D ReadyPlayerMeImage { get; set; }

    private static List<string> AvatarAddresses { get; set; }

    private static List<Texture2D> AvatarScreenshots { get; set; }

    private static int NumSpawnpoints { get; set; }

    private static AvatarControllerType AvatarControllerTypes { get; set; }

    private static UnityEvent AvatarControllerEvent { get; set; } = new UnityEvent();


    public static async Task Load()
    {
        if(AvatarAddresses == null) await LoadAvatarAddresses();
        if(AvatarScreenshots == null) await LoadAvatarScreenshots();
    }


    public static void UpdateTab(int spawnPoints, AvatarControllerType avatarControllerTypes)
    {
        NumSpawnpoints = spawnPoints;
        AvatarControllerTypes = avatarControllerTypes;
        AvatarControllerEvent.Invoke();
    }


    public void Init()
    {
        AvatarDropdown.onValueChanged.AddListener(UpdateAvatarPreview);
        AvatarTypeDropdown.onValueChanged.AddListener(ChangeAvatarSelectionType);
        SetMetadataValues();
        AvatarControllerEvent.AddListener(() =>
        {
            SetMetadataValues();
        });
    }


    private void SetMetadataValues() 
    {
        SetAvatarDropdownOptions();
        SetSpawnDropdownOptions();
        SetTypeDropdownOptions();
    }


    private void SetAvatarDropdownOptions()
    {
        List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>(AvatarAddresses.Count);
        foreach (string address in AvatarAddresses)
        {
            options.Add(new TMP_Dropdown.OptionData((address.Substring(address.LastIndexOf("/") + 1)).Replace(".prefab", "")));
        }
        AvatarDropdown.options = options;
    }


    private void SetTypeDropdownOptions()
    {
        List<TMP_Dropdown.OptionData> optionsList = new List<TMP_Dropdown.OptionData>();
        if (AvatarControllerTypes.HasFlag(AvatarControllerType.Sitting)) { optionsList.Add(new TMP_Dropdown.OptionData(AvatarControllerType.Sitting.ToString())); }
        if (AvatarControllerTypes.HasFlag(AvatarControllerType.Walking)) { optionsList.Add(new TMP_Dropdown.OptionData(AvatarControllerType.Walking.ToString())); }
        if (AvatarControllerTypes.HasFlag(AvatarControllerType.SomethingElseForTesting)) { optionsList.Add(new TMP_Dropdown.OptionData(AvatarControllerType.SomethingElseForTesting.ToString())); }

        AvatarControllerDropdown.options = optionsList;
    }


    private void SetSpawnDropdownOptions()
    {
        List<TMP_Dropdown.OptionData> optionsList = new List<TMP_Dropdown.OptionData>();

        for (int i = 1; i <= NumSpawnpoints; ++i)
        {
            optionsList.Add(new TMP_Dropdown.OptionData(i.ToString()));
        }
        SpawnDropdown.options = optionsList;
    }


    private static async Task LoadAvatarAddresses()
    {
        AsyncOperationHandle<IList<IResourceLocation>> operationHandle = Addressables.LoadResourceLocationsAsync("ReadyPlayerMeAvatar");
        AvatarAddresses = ((await operationHandle.Task).Select(x => x.PrimaryKey)).ToList();
        AvatarAddresses.Sort();
        Addressables.Release(operationHandle);
    }


    private static async Task LoadAvatarScreenshots()
    {
        AsyncOperationHandle<IList<Texture2D>> operationHandle = Addressables.LoadAssetsAsync<Texture2D>("RPM Screenshots");
        AvatarScreenshots = (await operationHandle.Task).ToList();
        AvatarScreenshots.Sort((x, y) => { return x.name.CompareTo(y.name); });
        //Addressables.Release(operationHandle);
    }

    
    private void UpdateAvatarPreview(int value)
    {
        AvatarPreview.texture = AvatarScreenshots[value];
    }


    public void ChangeAvatarSelectionType(int value)
    {
        switch(value)
        {
            case 0:
                AvatarURLInput.gameObject.SetActive(false);
                AvatarDropdown.gameObject.SetActive(true);
                UpdateAvatarPreview(AvatarDropdown.value);
                break;

            case 1:
                AvatarDropdown.gameObject.SetActive(false);
                AvatarURLInput.gameObject.SetActive(true);
                AvatarPreview.texture = ReadyPlayerMeImage;
                break;
        }
    }


    public ActorSettings GetSettings()
    {
        AvatarControllerType avatarControllerType = AvatarControllerType.Sitting;
        switch (AvatarControllerDropdown.captionText.text) 
        {
            case "Sitting":
                avatarControllerType = AvatarControllerType.Sitting; 
                break;
            case "Walking":
                avatarControllerType = AvatarControllerType.Walking;
                break;
        }
        ActorSettings settings = new ActorSettings()
        {
            ActorName = Header.text,
            AvatarURL = AvatarURLInput.text,
            DefaultAvatar = AvatarAddresses[AvatarDropdown.value],
            Spawn = SpawnDropdown.value,
            AvatarController = avatarControllerType,
        };

        return settings;
    }


    public void SetSettings(ActorSettings settings) 
    {        
        Header.text = settings.ActorName;
        AvatarURLInput.text = settings.AvatarURL;
        AvatarDropdown.value = AvatarAddresses.IndexOf(settings.DefaultAvatar);
        SpawnDropdown.value = settings.Spawn;
        AvatarControllerDropdown.value = AvatarControllerDropdown.options.FindIndex(option => option.text == settings.AvatarController.ToString());
    }
}
