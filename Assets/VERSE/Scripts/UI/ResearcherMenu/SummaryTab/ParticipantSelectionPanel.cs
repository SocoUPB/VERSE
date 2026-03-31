using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace VERSE 
{
    public class ParticipantSelectionPanel : MonoBehaviour
    {
        [field: SerializeField]
        private TMP_Text ActorTextField { get; set; }

        [field: SerializeField]
        private TMP_Dropdown ParticipantDropdown { get; set; }

        //Events 
        public UnityEvent<ParticipantSelectionPanel, int> OnParticipantDropdownValueChanged { get; set; } = new UnityEvent<ParticipantSelectionPanel, int>();

        // 
        public string ActorName { get => ActorTextField.text; set => ActorTextField.text = value; }

        public int ParticipantDropdownIndex { get => ParticipantDropdown.value; set => ParticipantDropdown.value = value; }

        public string ParticipantDropdownUsername { get => ParticipantDropdown.captionText.text; }



        public List<TMP_Dropdown.OptionData> ParticipantDropdownOptions {  get => ParticipantDropdown.options;  set => ParticipantDropdown.options = value; }



        //Dropdown ui event
        public void ParticipantDropdownChanged()
        {
            OnParticipantDropdownValueChanged.Invoke(this, ParticipantDropdown.value);
        }
    }
}