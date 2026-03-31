using System.IO;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace VERSE 
{
    /// <summary>
    /// Top-level interface for the GUI.
    /// Class that handles setup, loading, resetting and enabling/disabling of different views/menus and communication between them and other parts of the program. 
    /// Exceptions: 
    /// -<see cref="ParticipantPanelBehaviour"/> directly communicating with <see cref="NetworkAvatar"/>
    /// -<see cref="ScreenController"/> directly interacting with the virtual environment
    /// -Camera movement/positions through buttons clicks and mouse/keyboard input
    /// </summary>
    public class UserInterfaceManager : MonoBehaviour
    {
        [field: SerializeField]
        public ExperimentManager ExperimentManager { get; set; }

        [field: SerializeField]
        public Canvas Canvas { get; private set; }

        [field: SerializeField]
        private TMP_Text VersionTextField { get; set; }

        [field: SerializeField]
        private GameObject IconVERSE { get; set; }

        [field: SerializeField]
        private Button DocumentationButton { get; set; }


        [field: Header("Views")]
        [field: SerializeField]
        private StartViewController StartView { get; set; }

        [field: SerializeField]
        private ParticipantMenuController ParticipantMenu { get; set; }

        [field: SerializeField]
        private ResearcherMenuController ResearcherMenu { get; set; }

        [field: SerializeField]
        private ResearcherViewController ResearcherView { get; set; }

        public string ResearcherName { get => StartView.ResearcherName; }


        private void Start()
        {
            VersionTextField.text = $"VERSION {Constants.VERSION_NUMBER}";
        }


        public async Task StartSession(string username, ClientType type, string code, ServerRegion region)
        {
            ConnectionResult result = await ExperimentManager.StartSession(username, type, code, region);

            switch (result)
            {
                case ConnectionResult.Connected:
                    await LoadMenu(type);
                    break;

                case ConnectionResult.UsernameNotUnique:
                    StartView.SwitchViewState(true, "Username taken. Try again.");
                    break;

                case ConnectionResult.ResearcherAlreadyConnected:
                    StartView.SwitchViewState(true, "Researcher already connected.");
                    break;

                case ConnectionResult.CouldNotConnect:
                    StartView.SwitchViewState(true, "Couldn't connect. Try again.");
                    break;

                default:
                    break;
            }
        }


        public async void StartVR()
        {
            await SceneManager.LoadScene("Assets/VERSE/Scenes/Other/Waiting Room.unity");
            StartCoroutine(ExperimentManager.StartVRParticipant(AvatarControllerType.Sitting, 0));
            Canvas.gameObject.SetActive(false);
        }


        public void IntializeExperiment()
        {
            ExperimentSettings settings = ResearcherMenu.GetExperimentSettings(NetworkManager.GetNetworkClientInterface(StartView.Username).ClientType
                != ClientType.Hybrid ? StartView.Username : StartView.ResearcherName);
            ExperimentManager.IntializeExperimentResearcher(settings);
        }


        public async Task LoadMenu(ClientType clientType)
        {
            if (clientType == ClientType.Participant)
            {
                ParticipantMenu.Load(StartView);
            }
            if (clientType == ClientType.Researcher || clientType == ClientType.Hybrid)
            {
                await ResearcherMenu.Load();
            }
            StartView.gameObject.SetActive(false);
        }


        public void LoadResearcherView(ExperimentSettings settings, IVirtualEnvironmentManager virtualEnvironmentManager)
        {
            VersionTextField.gameObject.SetActive(false);
            IconVERSE.gameObject.SetActive(false);
            DocumentationButton.gameObject.SetActive(false);
            ResearcherView.Load(settings, virtualEnvironmentManager);
            ResearcherMenu.gameObject.SetActive(false);
        }


        public void ReturnToStartView()
        {
            ExperimentManager.DisconnectFromSetup();
            StartView.ResetView();
            StartView.gameObject.SetActive(true);
        }


        public void StartExperimentResearcher()
        {
            ExperimentManager.StartExperimentResearcher();
        }


        public void StopExperimentResearcher()
        {
            StartView.ResetView();
            ResearcherView.ResetView();
            ResearcherView.gameObject.SetActive(false);
            StartView.gameObject.SetActive(true);
            IconVERSE.gameObject.SetActive(true);
            VersionTextField.gameObject.SetActive(true);
            DocumentationButton.gameObject.SetActive(true);
            ExperimentManager.StopExperimentResearcher();
        }


        public void StopExperimentParticipant()
        {
            StartView.ResetView();
            StartView.gameObject.SetActive(true);
            ParticipantMenu.gameObject.SetActive(false);
            Canvas.gameObject.SetActive(true);
        }


        public void OpenDocumentation() 
        {
            string fileName = "VERSE-User-Manual.pdf";
            string filePath = Path.Combine(Application.streamingAssetsPath, fileName);

            
            System.Uri uri = new System.Uri(filePath);
            Application.OpenURL(filePath);
        }
    }
}
