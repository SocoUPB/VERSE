using UnityEngine;
using VERSE;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using System.Linq;
using UnityEngine.UI;
using UnityEditor;
using TMPro;


public class ParticipantsTabBehaviour : MonoBehaviour
{
    [field: SerializeField]
    private GameObject ParticipantSelectionPrefab { get; set; }

    [field: SerializeField]
    private Transform ParticipantSelectionArea { get; set; }

    [field: SerializeField]
    private Scrollbar Scrollbar { get; set; }

    [field: SerializeField]
    private RawImage AvatarPreview { get; set; }



    private List<ParticipantSelectionPanelBehaviour> ParticipantSelectionPanelList = new List<ParticipantSelectionPanelBehaviour>();

    private List<string> AvatarAddresses { get; set; }

    private List<Texture2D> AvatarScreenshots { get; set; }


    
    public List<ActorSettings> Participants
    {
        get
        {
            List<ActorSettings> participants = new List<ActorSettings>();
            for (int i = 0; i < ParticipantSelectionPanelList.Count; ++i)
            {
                if (ParticipantSelectionPanelList[i].ParticipantDropdownIndex != 0) participants.Add(new ActorSettings()
                {
                    ActorName = ParticipantSelectionPanelList[i].ParticipantDropdownUsername,
                    AvatarURL = ParticipantSelectionPanelList[i].AvatarURL,
                    DefaultAvatar = AvatarAddresses[ParticipantSelectionPanelList[i].AvatarIndex],
                    Spawn = ParticipantSelectionPanelList[i].SpawnIndex,
                    AvatarController = ParticipantSelectionPanelList[i].AvatarControllerType,
                });
            }
            return participants;
        }
    }


    private void Awake()
    {
        NetworkManager.OnNetworkClientInterfaceSpawned.AddListener((client) => UpdateParticipantDropdownOptions(client, true));
        NetworkManager.OnNetworkClientInterfaceDespawned.AddListener((client) => UpdateParticipantDropdownOptions(client, false));
    }


    public async Task Load() 
    {
        await LoadAvatarAddresses();
        await LoadAvatarScreenshots();
    }


    private async Task LoadAvatarAddresses()
    {
        AsyncOperationHandle<IList<IResourceLocation>> operationHandle = Addressables.LoadResourceLocationsAsync("ReadyPlayerMeAvatar");
        AvatarAddresses = ((await operationHandle.Task).Select(x => x.PrimaryKey)).ToList();
        AvatarAddresses.Sort();
        Addressables.Release(operationHandle);
    }


    private async Task LoadAvatarScreenshots()
    {
        AsyncOperationHandle<IList<Texture2D>> operationHandle = Addressables.LoadAssetsAsync<Texture2D>("RPM Screenshots");
        AvatarScreenshots = (await operationHandle.Task).ToList();
        AvatarScreenshots.Sort((x, y) => { return x.name.CompareTo(y.name); });
        Addressables.Release(operationHandle);
    }


    public void UpdateTab(int maxNumParticipants, int numSpawnpoints, AvatarControllerType avatarControllerTypes)
    {
        ParticipantSelectionPanelList.ForEach(x => { x.gameObject.SetActive(false); Destroy(x.gameObject); });
        ParticipantSelectionPanelList.Clear();

        for (int i = 0; i < maxNumParticipants; ++i)
        {
            ParticipantSelectionPanelBehaviour participantSelection = Instantiate(ParticipantSelectionPrefab, ParticipantSelectionArea).GetComponent<ParticipantSelectionPanelBehaviour>();
            participantSelection.Load(AvatarAddresses, numSpawnpoints, i + 1, avatarControllerTypes);
            
            participantSelection.OnAvatarDropdownChanged.AddListener(UpdateAvatarPreview);
            participantSelection.OnParticipantDropdownValueChanged.AddListener(UpdateParticipantDropdownSelected);
            participantSelection.OnSpawnDropdownChanged.AddListener((x) => Debug.Log("Spawn changed"));

            ParticipantSelectionPanelList.Add(participantSelection);
        }
        SetParticipantDropdownOptions();
        Scrollbar.value = 1;
        ParticipantSelectionPanelList[0].SetFocused();
    }


    private void UpdateAvatarPreview(int value) 
    {
        AvatarPreview.texture = AvatarScreenshots[value];
    }


    public void LateUpdate()
    {
        Scrollbar.size = 0.1f;
    }


    #region Participant dropdown update
    public void UpdateParticipantDropdownSelected(ParticipantSelectionPanelBehaviour selectionPanel, int index)
    {
        foreach (var participantSelectionPanel in ParticipantSelectionPanelList)
        {
            if (participantSelectionPanel != selectionPanel)
            {
                if (participantSelectionPanel.ParticipantDropdownIndex == index)
                {
                    participantSelectionPanel.ParticipantDropdownIndex = 0;
                }
            }
        }
    }

    public void UpdateParticipantDropdownOptions(NetworkClientInterface networkClient, bool spawned)
    {
        if (!spawned)
        {
            foreach(var panel in ParticipantSelectionPanelList) 
            {
                panel.ParticipantDropdownIndex = 0;
            }
            /*
             * There is some bug in here or unity dropdowns work in mysterious ways. When disconnecting sometimes another dropdown is set to zero for now we just set all to zero on disconnects.
            int oldIndex = 0;
            for (int i = 0; i < ParticipantSelectionPanelList[0].ParticipantDropdownOptions.Count; i++)
            {
                if (ParticipantSelectionPanelList[0].ParticipantDropdownOptions[i].text == networkClient.Username) oldIndex = i;
            }
            ParticipantSelectionPanelList.ForEach(panel => { if (panel.ParticipantDropdownIndex == oldIndex) panel.ParticipantDropdownIndex = 0; });
            ParticipantSelectionPanelList.ForEach(panel => { if (panel.ParticipantDropdownIndex > oldIndex) panel.ParticipantDropdownIndex -= 1 ; });*/ 
        }
        SetParticipantDropdownOptions();
    }


    private void SetParticipantDropdownOptions() 
    {
        List<TMP_Dropdown.OptionData> optionsList = new List<TMP_Dropdown.OptionData>();

        optionsList.Add(new TMP_Dropdown.OptionData("None"));
        foreach (var client in NetworkManager.GetNetworkClientInterfaces())
        {
            if (client.ClientType == ClientType.Participant || client.ClientType == ClientType.Hybrid)
            {
                optionsList.Add(new TMP_Dropdown.OptionData($"{client.Username}"));
            }
        }

        foreach (var participantSelectionPanel in ParticipantSelectionPanelList)
        {
            participantSelectionPanel.ParticipantDropdownOptions = optionsList;
        }
    }
    #endregion
}
