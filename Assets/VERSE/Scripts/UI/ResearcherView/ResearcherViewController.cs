using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.Analytics;
using RootMotion.Demos;
using Unity.XR.CoreUtils;
using UnityEditor;


namespace VERSE 
{
    public class ResearcherViewController : MonoBehaviour
    {
        [field: SerializeField]
        private UserInterfaceManager UserInterfaceManager { get; set; }


        [field: Header("Prefabs")]
        [field: SerializeField]
        private GameObject CameraPositionButtonPrefab { get; set; }

        [field: SerializeField]
        private GameObject ParticpantPanelPrefab { get; set; }

        [field: SerializeField]
        private GameObject NameTagPrefab { get; set; }



        [field: Header("Left Panel UI Elements")]
        [field: SerializeField]
        private ScreenFormatButtonBehaviour[] ScreenFormatButtons { get; set; }

        [field: SerializeField]
        private GameObject CameraScrollArea { get; set; }



        [field: Header("Right Panel UI Elements")]
        [field: SerializeField]
        private GameObject ParticipantScrollArea { get; set;}

        public List<ParticipantPanelBehaviour> ParticipantPanels { get; private set; }



        [field: Header("Main Panel UI Elements")]
        [field: SerializeField]
        private GameObject[] ScreenPanels { get; set; }

        public List<NameTagBehaviour> NameTags { get; private set; }


        [field: Header("Bottom Panel UI Elements")]
        [field: SerializeField]
        private GameObject BottomPanelBody { get; set; }

        [field: SerializeField]
        private TMP_Dropdown BottomPanelDropdown { get; set; }

        [field: SerializeField]
        private List<GameObject> PanelList { get; set; }

        [field: SerializeField]
        private ExperimentControlPanelBehaviour ExperimentControlPanel { get; set; }


        //non-serialized properties
        private int standardPanelsCount { get; set; }

       


        //Further dropdown menus that might be implemented later on: AvatarLoader(directly change avatars in experiment), Video Recording, Data Tracking, Notes

        public void StartExperiment() 
        {
            UserInterfaceManager.StartExperimentResearcher();
        }


        public void StopExperiment() 
        {
            UserInterfaceManager.StopExperimentResearcher();
        }


        public void Load(ExperimentSettings settings, IVirtualEnvironmentManager virtualEnvironmentManager) 
        {
            standardPanelsCount = PanelList.Count; //Set it here as we call SetActive only after adding more to list (start and awake don't work)

            Camera[] cameras = virtualEnvironmentManager.Cameras;
            Transform[] cameraPositions = virtualEnvironmentManager.CameraPositions;
            VirtualEnvironmentController[] controllers = virtualEnvironmentManager.Controllers;

            AddCameraButtons(cameras, cameraPositions);
            AddParticipantPanels(settings.Participants, cameras);
            AddNameTags(settings.Participants, cameras);

            SetupCameras(cameras, cameraPositions);
            SetupScreenPanels(cameras);

            SetupControllerPanels(controllers);

            //ExperimentControlPanel.SetupPanel(settings.VoiceChatEnabled);

            gameObject.SetActive(true);
        }


        public void ResetView() 
        {
            RemoveAddedPrefabs(CameraScrollArea);
            RemoveAddedPrefabs(BottomPanelBody, standardPanelsCount);

            RemoveAddedPrefabs(ParticipantPanels);
            RemoveAddedPrefabs(NameTags);
            
            PanelList.RemoveRange(standardPanelsCount, PanelList.Count - standardPanelsCount);
            BottomPanelDropdown.options.RemoveRange(standardPanelsCount, BottomPanelDropdown.options.Count - standardPanelsCount);
        }


        private void RemoveAddedPrefabs<T>(List<T> behaviours) where T : MonoBehaviour
        {
            foreach (MonoBehaviour behaviour in behaviours)
            {
                behaviour.gameObject.SetActive(false);
                Destroy(behaviour.gameObject);
            }
        }


        private void RemoveAddedPrefabs(GameObject parentObject, int startIndex = 0) 
        {
            for (int i = startIndex; i < parentObject.transform.childCount; ++i)
            {
                GameObject childObject = parentObject.transform.GetChild(i).gameObject;
                childObject.SetActive(false);
                Destroy(childObject);
            }
        }
    

        private void AddCameraButtons(Camera[] cameras, Transform[] cameraPositions) 
        {
            foreach (var position in cameraPositions)
            {
                CameraPositionButton cameraPositionButton = Instantiate(CameraPositionButtonPrefab, CameraScrollArea.transform).GetComponent<CameraPositionButton>();
                cameraPositionButton.Cameras = cameras;
                cameraPositionButton.ButtonText.text = position.gameObject.name;
                cameraPositionButton.CameraPosition = position;
            }
        }


        private void AddParticipantPanels(List<string> participants, Camera[] cameras) 
        {
            ParticipantPanels = new List<ParticipantPanelBehaviour>();
            foreach(var participant in participants) 
            {
                if (participant == "None") {  continue; }
                ParticipantPanelBehaviour participantPanel = Instantiate(ParticpantPanelPrefab, ParticipantScrollArea.transform).GetComponent<ParticipantPanelBehaviour>();
                ParticipantPanels.Add(participantPanel);
                participantPanel.Username = participant;
                participantPanel.FollowViewButton.Cameras = cameras;
            }
        }


        private void AddNameTags(List<string> participants, Camera[] cameras) 
        {
            NameTags = new List<NameTagBehaviour>(participants.Count * cameras.Length);
            foreach (var participant in participants) 
            {
                NameTagBehaviour nameTagPrimaryCam = Instantiate(NameTagPrefab, null).GetComponent<NameTagBehaviour>();
                NameTagBehaviour nameTagSecondaryCam = Instantiate(NameTagPrefab, null).GetComponent<NameTagBehaviour>();

                nameTagPrimaryCam.CameraToViewFrom = cameras[0];
                nameTagSecondaryCam.CameraToViewFrom = cameras[1];

                nameTagPrimaryCam.Username = participant;
                nameTagSecondaryCam.Username = participant;

                nameTagPrimaryCam.gameObject.SetLayerRecursively(11); //11 is primary cam layer => only seen by primary camera
                nameTagSecondaryCam.gameObject.SetLayerRecursively(12); //12 is secondary cam layer => only seen by secondary camera

                NameTags.Add(nameTagPrimaryCam);
                NameTags.Add(nameTagSecondaryCam);
            }
        }


        private void SetupCameras(Camera[] cameras, Transform[] cameraPositions) 
        {
            // Set camera position for both cameras to the first position given and give cams movement script if they don't have it (needs to be done before activating any panel) and active the cameras
            foreach (var cam in cameras)
            {
                cam.gameObject.SetActive(false);
                cam.transform.position = cameraPositions[0].position;
                cam.transform.rotation = cameraPositions[0].rotation;
                if (cam.GetComponent<CameraMovement>() == null)
                {
                    cam.AddComponent<CameraMovement>();
                }
            }
        }


        private void SetupScreenPanels(Camera[] cameras) 
        {
            foreach (var Screen in ScreenPanels)
            {
                for (int i = 0; i < Screen.transform.childCount; ++i)
                {
                    Screen.transform.GetChild(i).GetComponent<ScreenPanelBehaviour>().Camera = cameras[i];
                    Screen.transform.GetChild(i).GetComponent<ScreenPanelBehaviour>().CameraIndex = i;
                }
            }
            //Load SingleScreen // Should be called after SetupCameras, SetupCameras disables the cams, while the Awake method in ScreenPanel sets cameras active again.
            ScreenPanels[0].SetActive(true);
        }


        private void SetupControllerPanels(VirtualEnvironmentController[] virtualEnvinronmentControllers)
        {
            RectTransform bodyRT = BottomPanelBody.GetComponent<RectTransform>();

            foreach (var controller in virtualEnvinronmentControllers)
            {
                if (controller.ControlPanel == null) continue; // not every controller might have a control panel instead it might just set up something in the environment!
                controller.ControlPanel.SetActive(false);

                RectTransform panelRT = controller.ControlPanel.GetComponent<RectTransform>();
                panelRT.SetParent(bodyRT);
                panelRT.localPosition = Vector3.zero;
                panelRT.sizeDelta = bodyRT.rect.size;
                panelRT.localScale = new Vector3(1, 1, 1);

                BottomPanelDropdown.options.Add(new TMP_Dropdown.OptionData(controller.Name));

                PanelList.Add(controller.ControlPanel);
            }
            BottomPanelDropdown.onValueChanged.AddListener(OnPanelDropdownChanged);
        }


        public void OnPanelDropdownChanged(int i)
        {
            foreach(GameObject panel in PanelList)
            {
                panel.SetActive(false);
            }
            PanelList[i].SetActive(true);
        }


        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab)) 
            {
                int val = BottomPanelDropdown.value + (Input.GetKeyDown(KeyCode.LeftShift) ? -1 : 1);
                if (val > PanelList.Count - 1) val = 0;
                BottomPanelDropdown.value = val;
            }
        }
    }
}