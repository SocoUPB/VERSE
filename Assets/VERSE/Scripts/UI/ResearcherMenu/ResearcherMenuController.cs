using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;


namespace VERSE 
{
    public class ResearcherMenuController : MonoBehaviour
    {
        [field: SerializeField]
        private UserInterfaceManager UserInterfaceManager { get; set; }

        [field: SerializeField]
        private TabMenuController TabMenu { get; set; }

        [field: SerializeField]
        private GameObject ClientMenu { get; set; }

        [field: SerializeField]
        private GameObject ReturnButton { get; set; }

        [field: SerializeField]
        private GameObject ActorSettingsTabPrefab { get; set; }


        [field: Header("Tabs")]
        [field: SerializeField]
        private StartTabBehaviour StartTab { get; set; }

        [field: SerializeField]
        private EnvironmentTabBehaviour EnvironmentTab { get; set; }

        [field: SerializeField]
        private SettingsTabBehaviour SettingsTab { get; set; }

        [field: SerializeField]
        private ActorsTabBehaviour ActorsTab { get; set; }

        [field: SerializeField]
        private SummaryTabBehaviour SummaryTab { get; set; }

        private List<CustomSettingsTabBehaviour> CustomTabs { get; set; } = new List<CustomSettingsTabBehaviour>();

        private List<ActorSettingsTabBehaviour> ActorSettingsTabs { get; set; } = new List<ActorSettingsTabBehaviour>();


        private void Awake()
        {
            NetworkManager.OnNetworkClientInterfaceSpawned.AddListener((client) => SummaryTab.UpdateParticipantDropdownOptions(client, true));
            NetworkManager.OnNetworkClientInterfaceDespawned.AddListener((client) => SummaryTab.UpdateParticipantDropdownOptions(client, false));
        }


        public async Task Load()
        {
            TabMenu.gameObject.SetActive(true);
            ClientMenu.gameObject.SetActive(true);
            ReturnButton.gameObject.SetActive(true);

            EnvironmentTab.OnEnvironmentMetadataLoaded.AddListener(UpdateTabs);

            await Task.WhenAll(EnvironmentTab.Load(), ActorSettingsTabBehaviour.Load());

            TabMenu.TabToggles[0].SetMenuTabActive(true);
            gameObject.SetActive(true);
        }


        private async void UpdateTabs(EnvironmentMetadata metadata)
        {
            ActorsTab.UpdateTab(metadata.MaxParticipants);
            ActorSettingsTabBehaviour.UpdateTab(metadata.SpawnPoints, metadata.AvatarControllerTypes);

            foreach (CustomSettingsTabBehaviour tab in CustomTabs)
            {
                Addressables.ReleaseInstance(tab.gameObject);
            }

            CustomTabs.Clear();

            foreach (var tabAddress in metadata.CustomTabAddresses)
            {
                CustomSettingsTabBehaviour loadedTab = (await Addressables.InstantiateAsync(tabAddress, transform).Task).GetComponent<CustomSettingsTabBehaviour>();
                CustomTabs.Add(loadedTab);
                loadedTab.gameObject.SetActive(false);
            }

            TabMenu.UpdateTabs(CustomTabs);
        }


        public void AddActorSettingsTab(TMP_InputField.OnChangeEvent actorNameChanged)
        {
            ActorSettingsTabBehaviour actorSettings = Instantiate(ActorSettingsTabPrefab, transform).GetComponent<ActorSettingsTabBehaviour>();
            ActorSettingsTabs.Add(actorSettings);
            actorSettings.Init();
            actorNameChanged.AddListener((string name) => actorSettings.Header.text = name);

            TabMenu.AddActorSettingsTabToggle(actorSettings.gameObject, actorNameChanged);
        }


        public void RemoveActorSettingsTab(int index)
        {
            ActorSettingsTabs[index].gameObject.SetActive(false);
            Destroy(ActorSettingsTabs[index]);
            ActorSettingsTabs.RemoveAt(index);

            TabMenu.RemoveActorSettingsTabToggle(index);
        }


        public ExperimentSettings GetExperimentSettings(string Researcher = "")
        {
            List<ActorSettings> actorSettings = new List<ActorSettings>();
            ActorSettingsTabs.ForEach(tab => actorSettings.Add(tab.GetSettings()));

            List<ICustomEnvironmentSettings> environmentSettings = new List<ICustomEnvironmentSettings>();
            CustomTabs.ForEach(tab => environmentSettings.Add(tab.GetSettings()));

            ExperimentSettings data = new ExperimentSettings()
            {
                Researcher = Researcher,
                Participants = SummaryTab.Participiants,
                ActorSettings = actorSettings,
                EnvironmentType = EnvironmentTab.EnvironmentType,
                Environment = EnvironmentTab.Environment,
                EnvironmentSettings = environmentSettings,
                //ExperimentSettings = SettingsTab.GetSettings(),
            };

            return data;
        }



        public IEnumerator SetExperimentSettings(ExperimentSettings settings)
        {
            EnvironmentTab.EnvironmentType = settings.EnvironmentType;
            EnvironmentTab.Environment = settings.Environment;

            //Remove all ui elements for the old actors and clears the lists in them 
            ActorsTab.RemoveAllActors();

            for (int i = 0; i < settings.ActorSettings.Count; i++) 
            {
                //this does also call "AddActorSettingsTab" which does append to the list of actor setting tabs 
                ActorsTab.AddActor(settings.ActorSettings[i].ActorName);
                ActorSettingsTabs[i].SetSettings(settings.ActorSettings[i]);
            }

            yield return new WaitUntil(() => CustomTabs.Count == settings.EnvironmentSettings.Count);

            //No need to remove the previous settings tabs. The correct custom setting tabs are already set through changing the environment and the subsequent "UpdateTabs"-call. 
            Debug.Log(CustomTabs.Count);
            for (int i = 0; i < CustomTabs.Count; i++)
            {
                Debug.Log(settings.EnvironmentSettings[i]);
                CustomTabs[i].SetSettings(settings.EnvironmentSettings[i]);
            }
            Debug.Log(settings);
        }


        public void ResetView()
        {
            EnvironmentTab.OnEnvironmentMetadataLoaded.RemoveListener(UpdateTabs);
         
            EnvironmentTab.gameObject.SetActive(false);
            SettingsTab.gameObject.SetActive(false);
            CustomTabs.ForEach(tab => tab.gameObject.SetActive(false));

            TabMenu.gameObject.SetActive(false);
            ClientMenu.gameObject.SetActive(false);
            ReturnButton.gameObject.SetActive(false);
        }


        // Is called when the return button with the X-icon is pressed
        public void ReturnToStartView() 
        {
            ResetView();
            gameObject.SetActive(false);
            UserInterfaceManager.ReturnToStartView();
        }


        // Is called when the initialize experiment button is pressed in the participants tab
        public void InitializeExperiment()
        {
            ResetView();
            UserInterfaceManager.IntializeExperiment();
        }
    }
}