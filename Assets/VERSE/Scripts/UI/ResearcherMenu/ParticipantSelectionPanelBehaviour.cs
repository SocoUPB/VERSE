using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace VERSE 
{
    public class ParticipantSelectionPanelBehaviour : MonoBehaviour
    {
        [field: SerializeField]
        private TMP_Text HeaderText { get; set; }

        [field: SerializeField]
        private TMP_Dropdown ParticipantDropdown { get; set; }

        [field: SerializeField]
        private TMP_Dropdown AvatarDropdown { get; set; }

        [field: SerializeField]
        private TMP_InputField AvatarURLInput { get; set; }

        [field: SerializeField]
        private TMP_Dropdown AvatarControllerDropdown { get; set; }

        [field: SerializeField]
        private TMP_Dropdown SpawnDropdown { get; set; }

        [field: SerializeField]
        private Image BackgroundImage {  get; set; }

        [field: SerializeField]
        private RectTransform Rect { get; set; }


        //Events 

        public UnityEvent<ParticipantSelectionPanelBehaviour, int> OnParticipantDropdownValueChanged { get; set; } = new UnityEvent<ParticipantSelectionPanelBehaviour, int>();

        public UnityEvent<int> OnAvatarDropdownChanged { get; private set; } = new UnityEvent<int>();

        public UnityEvent<int> OnSpawnDropdownChanged { get; private set; } = new UnityEvent<int>();

        private static UnityEvent<ParticipantSelectionPanelBehaviour> OnParticipantSettingPanelFocused { get; set; } = new UnityEvent<ParticipantSelectionPanelBehaviour>();


        //

        public int ParticipantDropdownIndex { get => ParticipantDropdown.value; set => ParticipantDropdown.value = value; }

        public string ParticipantDropdownUsername { get => ParticipantDropdown.captionText.text; }

        public List<TMP_Dropdown.OptionData> ParticipantDropdownOptions {  get => ParticipantDropdown.options;  set => ParticipantDropdown.options = value; }

        public string AvatarURL { get => AvatarURLInput.text; }

        public int AvatarIndex { get => AvatarDropdown.value; }

        public int SpawnIndex { get => SpawnDropdown.value; }

        public AvatarControllerType AvatarControllerType { get => (AvatarControllerType) Enum.Parse(typeof(AvatarControllerType), AvatarControllerDropdown.captionText.text);}

        private bool panelFocused { get; set; }



        public void Load(List<string> avatarAddresses, int numSpawnPoints, int participantNumber, AvatarControllerType avatarControllerTypes) 
        {
            OnParticipantSettingPanelFocused.AddListener(PanelFocused);
            SetAvatarDropdownOptions(avatarAddresses);
            SetTypeDropdownOptions(avatarControllerTypes);
            SetSpawnDropdownOptions(numSpawnPoints);
            HeaderText.text = "Settings Participant " + participantNumber.ToString() +":";
        }


        public void SetFocused() 
        {
            OnParticipantSettingPanelFocused.Invoke(this);
        }


        private void SetAvatarDropdownOptions(List<string> avatarAddresses) 
        {
            List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>(avatarAddresses.Count);
            foreach (string address in avatarAddresses) 
            {
                options.Add(new TMP_Dropdown.OptionData((address.Substring(address.LastIndexOf("/") + 1)).Replace(".prefab", "")));
            }
            AvatarDropdown.options = options;
        }


        private void SetTypeDropdownOptions(AvatarControllerType avatarControllerTypes)
        {
            List<TMP_Dropdown.OptionData> optionsList = new List<TMP_Dropdown.OptionData>();
            
            if (avatarControllerTypes.HasFlag(AvatarControllerType.Sitting)) { optionsList.Add(new TMP_Dropdown.OptionData(AvatarControllerType.Sitting.ToString())); }
            if (avatarControllerTypes.HasFlag(AvatarControllerType.Walking)) { optionsList.Add(new TMP_Dropdown.OptionData(AvatarControllerType.Walking.ToString())); }
            if (avatarControllerTypes.HasFlag(AvatarControllerType.SomethingElseForTesting)) { optionsList.Add(new TMP_Dropdown.OptionData(AvatarControllerType.SomethingElseForTesting.ToString())); }

            AvatarControllerDropdown.options = optionsList;
        }


        private void SetSpawnDropdownOptions(int numSpawns)
        {
            List<TMP_Dropdown.OptionData> optionsList = new List<TMP_Dropdown.OptionData>();

            for (int i = 1; i <= numSpawns; ++i)
            {
                optionsList.Add(new TMP_Dropdown.OptionData(i.ToString()));
            }
            SpawnDropdown.options = optionsList;
        }



        private void Update()
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(Rect, Input.mousePosition, null))
                {
                    if (EventSystem.current.currentSelectedGameObject == null)
                    {
                        OnParticipantSettingPanelFocused.Invoke(this);
                    }
                    else if (EventSystem.current.currentSelectedGameObject.transform.IsChildOf(transform)) 
                    {
                        OnParticipantSettingPanelFocused.Invoke(this);
                    }
                }
            }
        }



        private void PanelFocused(ParticipantSelectionPanelBehaviour participantPanel) 
        { 
            if (this == participantPanel && !panelFocused) 
            {
                panelFocused = true;
                BackgroundImage.color = Constants.UI_COLOR_BLUE;
                AvatarDropdownChanged();
                SpawnDropdownChanged();
            }
            else if (this != participantPanel) 
            {
                panelFocused = false;
                BackgroundImage.color = Constants.UI_COLOR_DARK_GREY;
            }
        }


        //Dropdown ui event
        public void AvatarDropdownChanged()
        {
            OnAvatarDropdownChanged.Invoke(AvatarDropdown.value);
        }


        //Dropdown ui event
        public void SpawnDropdownChanged()
        {
            OnSpawnDropdownChanged.Invoke(SpawnDropdown.value);
        }


        //Dropdown ui event
        public void ParticipantDropdownChanged()
        {
            OnParticipantDropdownValueChanged.Invoke(this, ParticipantDropdown.value);
        }


        //Arrow button function
        public void ChangeAvatarSelectionType(RectTransform buttonArrow)
        {
            if (AvatarDropdown.gameObject.activeSelf)
            {
                buttonArrow.rotation = Quaternion.Euler(0, 0, 270);
                AvatarDropdown.gameObject.SetActive(false);
                AvatarURLInput.gameObject.SetActive(true);
            }
            else
            {
                buttonArrow.rotation = Quaternion.Euler(0, 0, 90);
                AvatarURLInput.gameObject.SetActive(false);
                AvatarDropdown.gameObject.SetActive(true);
            }
        }
    }
}