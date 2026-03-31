using System.IO;
using Newtonsoft.Json;
using SimpleFileBrowser;
using TMPro;
using UnityEngine;

namespace VERSE
{
    public class StartTabBehaviour : MonoBehaviour
    {
        [field: SerializeField]
        private ResearcherMenuController ResearcherMenu { get; set; }

        [field: SerializeField]
        private TMP_Text LoadedConfig { get; set; }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }


        public void LoadConfig()
        {
            FileBrowser.SetDefaultFilter(".json");
            FileBrowser.ShowLoadDialog((paths) =>
            {
                LoadedConfig.text = $"Loaded Config: {Path.GetFileNameWithoutExtension(paths[0])}";
                string settings = File.ReadAllText(paths[0]);
                StartCoroutine(ResearcherMenu.SetExperimentSettings(JsonConvert.DeserializeObject<ExperimentSettings>(settings, new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.Auto })));
            }, null, FileBrowser.PickMode.Files, initialPath: Constants.CONFIG_PATH, title: "Load Config");
        }
    }
}