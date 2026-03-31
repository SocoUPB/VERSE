using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GLTFast.Materials;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.UI;

namespace VERSE 
{ 
    public class EnvironmentTabBehaviour : MonoBehaviour
    {
        [field: SerializeField]
        private TMP_Dropdown EnvironmentTypeDropdown { get; set; }

        [field: SerializeField]
        private TMP_Dropdown EnvironmentDropdown { get; set; }

        [field: SerializeField]
        private TMP_Text EnvironmentDescription { get; set; }   

        [field: SerializeField]
        private RawImage EnvironmentPreview { get; set; }   

        [field: SerializeField]
        private TMP_Text ParticipantNumber { get; set; }

        [field: SerializeField]
        private TMP_Text AvatarType { get; set; }

        [field: SerializeField]
        private TMP_Text Interaction { get; set; }

        [field: SerializeField]
        private EnvironmentSliderBehaviour PreviewSlider { get; set; }

        [field: SerializeField]
        private TMP_Dropdown EnvironmentComponentDescriptionDropdown { get; set; }

        [field: SerializeField]
        private TMP_Text EnvironmentComponentDescription { get; set; }

        


        //Non-serialized Properties
        private Dictionary<string, List<EnvironmentMetadata>> EnvironmentMetadataDict { get; set; }

        public UnityEvent<EnvironmentMetadata> OnEnvironmentMetadataLoaded { get; private set; } = new UnityEvent<EnvironmentMetadata>();

        public string EnvironmentType 
        { 
            get => EnvironmentTypeDropdown.captionText.text; 
            set => EnvironmentTypeDropdown.value = EnvironmentTypeDropdown.options.FindIndex(item => item.text == value);
        }


        public string Environment 
        { 
            get => EnvironmentMetadataDict[EnvironmentTypeDropdown.captionText.text][EnvironmentDropdown.value].EnvironmentPath; 
            set 
            {
                int index = EnvironmentMetadataDict[EnvironmentTypeDropdown.captionText.text].FindIndex(item => item.EnvironmentPath == value);
                if (index != -1) 
                {
                    EnvironmentDropdown.value = index;
                }
                else 
                {
                    Logger.LogDebug("Could not load environment metadata with the environment address provided in the config file.");
                }
            } 
        }
    


        public async Task Load() 
        {
            // No need to release the operation handle as we only load once and need the data over the whole lifetime of the program/ but we could also release it load it per single addresses if data gets too big
            if (EnvironmentMetadataDict == null)
            {
                EnvironmentTypeDropdown.onValueChanged.AddListener(SetEnvironmentDropdown);
                EnvironmentDropdown.onValueChanged.AddListener((_) => SetMetadata());
                PreviewSlider.OnValueChangedEvent.AddListener(SetPreviewImage);
                EnvironmentComponentDescriptionDropdown.onValueChanged.AddListener(SetComponentDescription);

                EnvironmentMetadataDict = new Dictionary<string, List<EnvironmentMetadata>>();
                List<string> environmentLabels = new List<string> { "Dyadic Environment Metadata" };

                if (Constants.DEVELOPER_MODE)
                {
                    environmentLabels.Add("Development Environment Metadata");
                }

                List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>(environmentLabels.Count);
                foreach (string label in environmentLabels)
                {
                    var operationHandle = Addressables.LoadAssetsAsync<EnvironmentMetadata>(label, null);
                    
                    List<EnvironmentMetadata> environmentMetadataList = (await operationHandle.Task).OrderBy(x => x.DropdownOrder).ToList();

                    string cleanKey = label.Replace("Environment Metadata", "").Trim();
                    EnvironmentMetadataDict.Add(cleanKey, new List<EnvironmentMetadata>(environmentMetadataList));
                    options.Add(new TMP_Dropdown.OptionData(cleanKey));
                }
                EnvironmentTypeDropdown.options = options;
                SetEnvironmentDropdown(0);
            }
        }

        
        private void SetEnvironmentDropdown(int value) 
        {
            List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
            Debug.Log(EnvironmentTypeDropdown.itemText.text);
            foreach(var metadata in EnvironmentMetadataDict[EnvironmentTypeDropdown.captionText.text]) 
            {
                options.Add(new TMP_Dropdown.OptionData(metadata.Name));
            }
            EnvironmentDropdown.options = options;
            EnvironmentDropdown.SetValueWithoutNotify(0);
            SetMetadata();
        }


        private void SetMetadata() 
        {
            EnvironmentMetadata selectedMetadata = EnvironmentMetadataDict[EnvironmentTypeDropdown.captionText.text][EnvironmentDropdown.value];
            OnEnvironmentMetadataLoaded.Invoke(selectedMetadata);

            if (selectedMetadata.MinParticipants == selectedMetadata.MaxParticipants)
            {
                ParticipantNumber.text = selectedMetadata.MinParticipants.ToString();
            } else 
            {
                ParticipantNumber.text = $"{selectedMetadata.MinParticipants.ToString()} - {selectedMetadata.MaxParticipants.ToString()}";
            }

            AvatarType.text = String.Empty;
            if (selectedMetadata.AvatarControllerTypes.HasFlag(AvatarControllerType.Sitting)) { if (AvatarType.text != String.Empty) { AvatarType.text += ", "; } AvatarType.text += "S";}
            if (selectedMetadata.AvatarControllerTypes.HasFlag(AvatarControllerType.Walking)) { if (AvatarType.text != String.Empty) { AvatarType.text += ", "; } AvatarType.text += "W"; }

            // Interactions if there ever are any

            EnvironmentDescription.text = selectedMetadata.Description;

            EnvironmentPreview.texture = selectedMetadata.EnvironmentScreenshots[0];

            List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
            options.Add(new TMP_Dropdown.OptionData("Overview"));
            foreach (var descriptionTuple in selectedMetadata.EnvironmentComponentDescriptions)
            {
                options.Add(new TMP_Dropdown.OptionData(descriptionTuple.Name));
            }
            EnvironmentComponentDescriptionDropdown.options = options;
            SetComponentDescription(0);

            PreviewSlider.Initialize(selectedMetadata.EnvironmentScreenshots.Count);
        }


        private void SetPreviewImage(float index) 
        {
           EnvironmentPreview.texture = EnvironmentMetadataDict[EnvironmentTypeDropdown.captionText.text][EnvironmentDropdown.value].EnvironmentScreenshots[(int)index];
        }


        private void SetComponentDescription(int index) 
        {
            if (index == 0) 
            {
                EnvironmentComponentDescription.text = "The Environment features the following environment controllers: \n\n";

                foreach (var tuple in EnvironmentMetadataDict[EnvironmentType][EnvironmentDropdown.value].EnvironmentComponentDescriptions) 
                {
                    EnvironmentComponentDescription.text += $"{tuple.Name}\n\n";
                }
            }
            else 
            {
                EnvironmentComponentDescription.text = EnvironmentMetadataDict[EnvironmentType][EnvironmentDropdown.value].EnvironmentComponentDescriptions[index - 1].Description;
            }
        }
    }
}