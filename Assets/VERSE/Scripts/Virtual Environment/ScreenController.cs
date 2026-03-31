using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Fusion;

namespace VERSE 
{
    public class ScreenController : VirtualEnvironmentController
    {
        // Controller Panel Elements
        [Header("Panel elements")]
        public TMP_Dropdown screenDropdown;
        public TMP_Dropdown imageDropdown;
        public Button LoadImageButton;
        public Button OpenImageFolderButton;

        // Virtual Environment References
        [Header("Scene References")]
        [field: SerializeField]
        public GameObject[] Screens { get; set; }

        [field: SerializeField]
        private Texture2D DefaultImage { get; set; }

        public string SelectedImage { get => Path.GetFileName(imageFilePaths[imageDropdown.value]); }


        // Fields
        public List<string> screenImages = new List<string>();
        private string folderName = "Images";
        private string folderPath;
        private string[] imageFilePaths;

        private void Reset()
        {
            Name = "Screen Controller";
            Description = "A controller allowing for changing images on different screens in the environment";
        }


        public void Awake()
        {
            folderPath = Path.Combine(Application.persistentDataPath, folderName);
            for (int i = 0; i < Screens.Length; ++i) 
            {
                Screens[i].GetComponent<Renderer>().material.mainTexture = DefaultImage;
                screenImages.Add(""); //empty string == default image
            }
        }


        public override void Setup(ICustomEnvironmentSettings? environmentSettings)
        {
            UpdateImageFilePaths();
            // Setup image dropdown
            List<TMP_Dropdown.OptionData> imageFileOptions = new List<TMP_Dropdown.OptionData>();
            foreach (string imageFilePath in imageFilePaths)
            {
                imageFileOptions.Add(new TMP_Dropdown.OptionData(Path.GetFileNameWithoutExtension(imageFilePath)));
            }
            imageDropdown.options = imageFileOptions;

            // Setup screen dropdown
            List<TMP_Dropdown.OptionData> screenOptions = new List<TMP_Dropdown.OptionData>();
            screenOptions.Add(new TMP_Dropdown.OptionData("All"));
            foreach (GameObject screen in Screens)
            {
                screenOptions.Add(new TMP_Dropdown.OptionData(screen.name));
            }
            screenDropdown.options = screenOptions;
        }


        public void LoadImage()
        {
            Logger.LogEvent($"Screen: {(screenDropdown.value == 0 ? "All" : Screens[screenDropdown.value - 1].name)} set to slide {SelectedImage}");
            RPC_LoadImage(screenDropdown.value, SelectedImage);
        }


        public void OpenImageFolder()
        {
            Setup(null);
            string urlPath = "file:///" + folderPath.Replace("\\", "/");
            Application.OpenURL(urlPath);
        }


        public void OnChanged(int i)
        {
            Setup(null);
        }


        public void SetScreenImage(int screenId, string fileName)
        {
            if (screenId == 0)
            {
                for (int i = 0; i < Screens.Length; ++i)
                {
                    Screens[i].GetComponent<Renderer>().material.mainTexture = LoadTexture(Path.Combine(folderPath, fileName));
                    screenImages[i] = fileName;
                }
            }
            else
            {
                Screens[screenId - 1].GetComponent<Renderer>().material.mainTexture = LoadTexture(Path.Combine(folderPath, fileName));
                screenImages[screenId - 1] = fileName;
            }
        }


        private Texture2D LoadTexture(string filePath)
        {
            if (File.Exists(filePath))
            {
                byte[] fileData = File.ReadAllBytes(filePath);
                Texture2D texture = new Texture2D(2, 2);

                if (texture.LoadImage(fileData))
                {
                    return texture;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }


        private void UpdateImageFilePaths()
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            imageFilePaths = Directory.GetFiles(folderPath);
        }


        #region Networking

        public async void AfterSpawned()
        {
            if (!HasStateAuthority)
            {
                RPC_RequestImageLoad(this.Object.Runner.LocalPlayer);
            }
        }


        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        public void RPC_RequestImageLoad(PlayerRef requestClient)
        {
            for (int i = 0; i < Screens.Length; ++i)
            {
                if (!string.IsNullOrEmpty(screenImages[i])) // if not at the default slide
                {
                    RPC_LoadImage(requestClient, i + 1, screenImages[i]);
                }
            }
        }


        [Rpc(sources: RpcSources.StateAuthority, targets: RpcTargets.All)]
        public void RPC_LoadImage(int screenId, string fileName)
        {
            SetScreenImage(screenId, fileName);
        }


        [Rpc(sources: RpcSources.StateAuthority, targets: RpcTargets.All)]
        public void RPC_LoadImage([RpcTarget] PlayerRef client, int screenId, string fileName)
        {
            Debug.Log($"In load image after request rpc {client}  screen id {screenId}  and file {fileName}");
            SetScreenImage(screenId, fileName);
        }
        #endregion
    }
}

