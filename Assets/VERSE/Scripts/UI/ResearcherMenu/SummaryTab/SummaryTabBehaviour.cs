using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using SimpleFileBrowser;
using TMPro;
using UnityEngine;
using VERSE;


public class SummaryTabBehaviour : MonoBehaviour
{
    [field: SerializeField]
    private UserInterfaceManager UserInterfaceManager { get; set; }

    [field: SerializeField]
    private GameObject ParticipantSelectionPrefab { get; set; }

    [field: SerializeField]
    private ResearcherMenuController ResearcherMenu {  get; set; }

    [field: SerializeField]
    private TMP_InputField SummaryText { get; set; }

    [field: SerializeField]
    private Transform ParticipantSelectionArea { get; set; }

    private List<ParticipantSelectionPanel> ParticipantSelectionPanelList { get; set; } = new List<ParticipantSelectionPanel>();


    public List<string> Participiants 
    {
        get 
        {
            List<string> participants = new List<string>();
            foreach (var selectionPanel in ParticipantSelectionPanelList) 
            {
                if (selectionPanel.ParticipantDropdownIndex != 0) 
                {
                    participants.Add(selectionPanel.ParticipantDropdownUsername);
                }
            }
            return participants;     
        } 
    }


    public void AddParticipantSelectionPanel(TMP_InputField.OnChangeEvent onValueChanged) 
    {
        ParticipantSelectionPanel actorSelectionPanel = Instantiate(ParticipantSelectionPrefab, ParticipantSelectionArea).GetComponent<ParticipantSelectionPanel>();
        ParticipantSelectionPanelList.Add(actorSelectionPanel);
        onValueChanged.AddListener((string name) => actorSelectionPanel.ActorName =  name);
        actorSelectionPanel.OnParticipantDropdownValueChanged.AddListener(UpdateActorDropdownSelected);
        actorSelectionPanel.OnParticipantDropdownValueChanged.AddListener((dummyValue, dummyInt) => OnEnable());
        SetParticipantDropdownOptions();
        //actorSelectionPanel.gameObject.SetActive(true);
    }


    public void RemoveParticipantSelectionPanel(int index) 
    {
        ParticipantSelectionPanelList[index].gameObject.SetActive(false);
        Destroy(ParticipantSelectionPanelList[index].gameObject);
        ParticipantSelectionPanelList.RemoveAt(index);
    }


    private void OnEnable()
    {
        SummaryText.caretPosition = 0;
        ExperimentSettings data = ResearcherMenu.GetExperimentSettings(UserInterfaceManager.ResearcherName);
        SummaryText.text = JsonConvert.SerializeObject(data, Formatting.Indented)
            .Replace(", Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null", "")
            .Replace("Assets/VERSE/Scenes/Rooms/", "")
            .Replace(".unity", "")
            .Trim('{', '}');

        SummaryText.textComponent.rectTransform.anchoredPosition = Vector2.zero;
    }


    public void SaveConfig()
    {
        ExperimentSettings data = ResearcherMenu.GetExperimentSettings(UserInterfaceManager.ResearcherName);
        string settings = JsonConvert.SerializeObject(data, new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.Auto});
        Debug.Log(settings);

        
        if (!Directory.Exists(Constants.CONFIG_PATH))
        {
            Directory.CreateDirectory(Constants.CONFIG_PATH);
        }

        FileBrowser.SetFilters(false, new FileBrowser.Filter("JSON Data", ".json"));
        Debug.Log(FileBrowser.SetDefaultFilter(".json"));


        FileBrowser.ShowSaveDialog((paths) => 
        {
            File.WriteAllText(paths[0], settings);
        }
        ,() => Debug.Log("Was not successful"), FileBrowser.PickMode.Files, false, Constants.CONFIG_PATH, string.Empty, "Save Settings", "Save");
    }


    #region Participant dropdown update
    public void UpdateActorDropdownSelected(ParticipantSelectionPanel selectionPanel, int index)
    {
        foreach (var actorSelectionPanel in ParticipantSelectionPanelList)
        {
            if (actorSelectionPanel != selectionPanel)
            {
                if (actorSelectionPanel.ParticipantDropdownIndex == index)
                {
                    actorSelectionPanel.ParticipantDropdownIndex = 0;
                }
            }
        }
    }


    public void UpdateParticipantDropdownOptions(NetworkClientInterface networkClient, bool spawned)
    {
        if (!spawned)
        {
            foreach (var panel in ParticipantSelectionPanelList)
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
        Debug.Log("Participant selection dropdowns are getting set");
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
