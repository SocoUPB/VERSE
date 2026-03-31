using System.Collections.Generic;
using UnityEngine;

namespace VERSE 
{
    [CreateAssetMenu(fileName = "SceneMetadata", menuName = "Scriptable Objects/SceneMetadata")]
    public class EnvironmentMetadata : ScriptableObject
    {
        [field: SerializeField]
        public string EnvironmentPath { get; set; }

        [field: SerializeField]
        public string Name { get; set; }

        [field: SerializeField]
        public string Description { get; set; }

        [field: SerializeField]
        public List<ComponentDescription> EnvironmentComponentDescriptions { get; set; } = new List<ComponentDescription>();

        [field: SerializeField]
        public int MinParticipants { get; set; }

        [field: SerializeField]
        public int MaxParticipants { get; set; }

        [field: SerializeField]
        public AvatarControllerType AvatarControllerTypes { get; set; }

        [field: SerializeField]
        public string DropdownOrder { get; set; }


        [field: SerializeField]
        public int SpawnPoints { get; set; }

        [field: SerializeField]
        public List<Texture2D> SpawnPointScreenshots { get; set; } = new List<Texture2D>();

        [field: SerializeField]
        public List<Texture2D> EnvironmentScreenshots { get; set; } = new List<Texture2D>();

        [field: SerializeField]
        public List<string> CustomTabAddresses { get; set; } = new List<string>();
    }
}


[System.Serializable]
public struct ComponentDescription
{
    public string Name;
    public string Description;
}
