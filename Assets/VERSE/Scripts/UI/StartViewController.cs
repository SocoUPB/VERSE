using DG.Tweening;
using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace VERSE 
{
    public class StartViewController : MonoBehaviour
    {
        [field: SerializeField]
        private UserInterfaceManager UserInterfaceManager { get; set; }

        [field: Header("Menu UI Elements")]

        [field: SerializeField]
        private TMP_Dropdown ClientTypeDropdown { get; set; }

        [field: SerializeField]
        private TMP_InputField UsernameInputField { get; set; }

        [field: SerializeField]
        private TMP_Text ResearcherNameTextField { get; set; }

        [field: SerializeField]
        private TMP_InputField ResearcherNameInputField { get; set; }

        [field: SerializeField]
        private TMP_Text SessionCodeTextField { get; set; }

        [field: SerializeField]
        private TMP_InputField SessioncodeInputField { get; set; }

        [field: SerializeField]
        private TMP_Text SeverRegionTextField { get; set; }

        [field: SerializeField]
        private TMP_Dropdown ServerRegionDropdown { get; set; }

        [field: SerializeField]
        private Button SessionButton { get; set; }

       

        private RectTransform RectTransformStartView { get; set; }

        private RectTransform RectTransformSessionButton { get; set; }

        private float StartViewHeight { get; set; }

        private float SessionButtonPositionY { get; set; }




        // Login menu properties
        public ServerRegion ServerRegion { get => ServerRegionDropdown.value switch { 1 => ServerRegion.Asia, 2 => ServerRegion.EU, 3 => ServerRegion.In, 4 => ServerRegion.Jp, 
                                                                                      5 => ServerRegion.Kr, 6 => ServerRegion.UAE, 7 => ServerRegion.US, _ => ServerRegion.Default }; }
        public ClientType ClientType { get => (ClientType)ClientTypeDropdown.value; }

        public string Username { get => UsernameInputField.text; /*private set { UsernameInputField.text = value;}*/ }

        public string ResearcherName { get => ResearcherNameInputField.text; }

        public string SessionCode { get => SessioncodeInputField.text; private set => SessioncodeInputField.text = value; }


        private void Start()
        {
            RectTransformStartView = GetComponent<RectTransform>();
            StartViewHeight = RectTransformStartView.sizeDelta.y;

            RectTransformSessionButton = SessionButton.gameObject.GetComponent<RectTransform>();
            SessionButtonPositionY = RectTransformSessionButton.localPosition.y;
        }


        // UpdateSessionButton is called whenever the value of usernameInputField or sessioncodeInputField changes
        public void UpdateSessionButton()
        {
            if ((UsernameInputField.text.Length != 0 && SessioncodeInputField.text.Length != 0 ) || (ClientType == ClientType.Hybrid && UsernameInputField.text.Length != 0 
                && ResearcherNameInputField.text.Length != 0))
            {
                SessionButton.interactable = true;
            }
            else
            {
                SessionButton.interactable = false;
            }
        }


        // OnSessionButtonClicked is called when the SessionButton is clicked
        public async void OnSessionButtonClicked()
        {
            SwitchViewState(false, ClientType.Hybrid == ClientType ? "Starting..." : "Connecting...");
            await UserInterfaceManager.StartSession(Username, ClientType, SessionCode, ServerRegion);
        }


        // OnClientTypeDropdownChanged is called when the dropdown value for the client type selection is changed
        public void OnClientTypeDropdownChanged(int value)
        {
            ClientType type = (ClientType)ClientTypeDropdown.value;

            if (type == ClientType.Hybrid) 
            {
                SwitchViewState(false, "Start session");
                ClientTypeDropdown.interactable = true;
                UsernameInputField.interactable = true;
                SessionCode = string.Empty;
                ServerRegionDropdown.value = 0;

                SessionCodeTextField.gameObject.SetActive(false);
                SessioncodeInputField.gameObject.SetActive(false);
                ServerRegionDropdown.gameObject.SetActive(false);
                SeverRegionTextField.gameObject.SetActive(false);   

                ResearcherNameTextField.gameObject.SetActive(true);
                ResearcherNameInputField.gameObject.SetActive(true);

                var navigation = UsernameInputField.navigation;
                navigation.selectOnDown = ResearcherNameInputField;
                UsernameInputField.navigation = navigation;

                DOTween.To(() => RectTransformStartView.sizeDelta, x => RectTransformStartView.sizeDelta = x, new Vector2(RectTransformStartView.sizeDelta.x, StartViewHeight - 150), duration: 0.4f);
                DOTween.To(() => RectTransformSessionButton.localPosition, x => RectTransformSessionButton.localPosition = x, 
                    new Vector3(RectTransformSessionButton.localPosition.x, SessionButtonPositionY + 150), duration: 0.4f);
                
            }
            else 
            {
                SwitchViewState(true, "Connect to session");
                SessionCodeTextField.gameObject.SetActive(true);
                SessioncodeInputField.gameObject.SetActive(true);
                ServerRegionDropdown.gameObject.SetActive(true);
                SeverRegionTextField.gameObject.SetActive(true);

                ResearcherNameTextField.gameObject.SetActive(false);
                ResearcherNameInputField.gameObject.SetActive(false);

                var navigation = UsernameInputField.navigation;
                navigation.selectOnDown = SessioncodeInputField;
                UsernameInputField.navigation = navigation;

                DOTween.To(() => RectTransformStartView.sizeDelta, x => RectTransformStartView.sizeDelta = x, new Vector2(RectTransformStartView.sizeDelta.x, StartViewHeight), duration: 0.4f);
                DOTween.To(() => RectTransformSessionButton.localPosition, x => RectTransformSessionButton.localPosition = x, 
                    new Vector3(RectTransformSessionButton.localPosition.x, SessionButtonPositionY), duration: 0.4f);
            }
            UpdateSessionButton();
        }


        public void SwitchViewState(bool interactable, string connectButtonText) 
        {
            ClientTypeDropdown.interactable = interactable;
            UsernameInputField.interactable = interactable;
            SessioncodeInputField.interactable = interactable;
            ServerRegionDropdown.interactable = interactable;
            SessionButton.interactable = interactable;
            SessionButton.GetComponentInChildren<TextMeshProUGUI>().text = connectButtonText;
        }



        public void ResetView()
        {
            //Usernames stay the same
            //Client type stays the same
            //No need to reset server region

            if (ClientType != ClientType.Hybrid) 
            {
                //Increasing session code by 1 (no need to remember session codes then)
                SessionCode = (long.Parse(SessionCode) + 1).ToString();

                //Reset state of view
                SwitchViewState(true, "Connect to session");
            }
            else 
            {
                SwitchViewState(true, "Start session");
                SessioncodeInputField.interactable = false;
                ServerRegionDropdown.interactable = false;
            }
        }
    }


    public enum ServerRegion
    {
        Default,
        Asia,
        EU,
        In,
        Jp,
        Kr,
        UAE,
        US,
    }
}