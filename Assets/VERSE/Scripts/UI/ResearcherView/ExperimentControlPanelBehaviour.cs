using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

namespace VERSE
{
    public class ExperimentControlPanelBehaviour : MonoBehaviour
    {
        [field: SerializeField]
        private ResearcherViewController ResearcherView { get; set; }

        [field: SerializeField]
        private GameObject ConfirmationWindowPrefab { get; set; }

        [field: SerializeField]
        private Timer[] ExperimentTimer { get; set; }

        [field: SerializeField]
        private Button StartExperimentButton { get; set; }

        [field: SerializeField]
        private Button StopExperimentButton { get; set; }

        [field: SerializeField]
        private Button NameTagsButton { get; set; }

        private bool NameTagsVisible { get; set; } = true;

        private bool VoiceChatEnabled { get; set; } = true;



        private void Start()
        {
            NetworkManager.OnAllNetworkAvatarSetupsFinished.AddListener(() => StartExperimentButton.interactable = true);
        }


        public void SetupPanel(bool voiceChatEnabled) 
        {
            VoiceChatEnabled = voiceChatEnabled;
        }


        public void StartExperiment()
        {
            foreach (Timer timer in ExperimentTimer)
            {
                timer.StartTimer();
            }

            StartExperimentButton.interactable = false;
            StopExperimentButton.interactable = true;
            
            foreach (var panel in ResearcherView.ParticipantPanels)
            {
                panel.ChangeAvatarVisibility(true);
                if (VoiceChatEnabled) panel.ChangeAvatarVoice(true);
            }
            ResearcherView.StartExperiment();
            Logger.LogEvent("Experiment started");
        }


        private void InstantiateConfirmationWindow(string customText, UnityAction callbackOnConfirm)
        {
            ConfirmationWindowBehavior confirmWindow = Instantiate(ConfirmationWindowPrefab, transform).GetComponent<ConfirmationWindowBehavior>();
            confirmWindow.Init(customText, callbackOnConfirm);
        }


        public void StopExperiment()
        {
            InstantiateConfirmationWindow("Stop Experiment?", () =>
            {
                Logger.LogEvent($"Experiment stopped, length of experiment: {ExperimentTimer[0].Text.text}");
                ResearcherView.StopExperiment();
                StopExperimentButton.interactable = false;

                foreach (Timer timer in ExperimentTimer)
                {
                    timer.StopTimer();
                }
            });
        }


        public void ChangeNameTagVisibility() 
        {
            NameTagsVisible = !NameTagsVisible;
            NameTagsButton.transform.GetChild(0).gameObject.GetComponent<TMP_Text>().text = NameTagsVisible ? "Hide Name Tags" : "Show Name Tags";
            foreach(var nameTag in ResearcherView.NameTags) 
            { 
                nameTag.ChangeVisibility(NameTagsVisible);
            }
            if (ExperimentManager.ExperimentState >= ExperimentState.Initialized) Logger.LogEvent($"Name tags {(NameTagsVisible ? "enabled" : "disabled")}.");
        }


        public void ParticipantsVoice(bool enable)
        { 
            foreach (var panel in ResearcherView.ParticipantPanels)
            {
                panel.ChangeAvatarVoice(enable);
            }
        }
    }
}