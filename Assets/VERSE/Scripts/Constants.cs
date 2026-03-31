using System.ComponentModel;
using System.IO;
using UnityEngine;



//So that we can use init with the old unity version and not build stuff twice if we forget to remove this when we built for a different .net version or upgrade the unity version.
#if NETSTANDARD2_0 || NETSTANDARD2_1 || NETCOREAPP2_0 || NETCOREAPP2_1 || NETCOREAPP2_2 || NETCOREAPP3_0 || NETCOREAPP3_1 || NET45 || NET451 || NET452 || NET6 || NET461 || NET462 || NET47 || NET471 || NET472 || NET48

namespace System.Runtime.CompilerServices
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    internal static class IsExternalInit { }
}

#endif



namespace VERSE 
{
    /// <summary>
    /// This class defines constants that are used in VERSE e.g. file paths, timestamps format strings, user interface colors, etc. as well as constants that control behaviours in VERSE (like DEBUG_MODE).
    /// The script inherits from MonoBehaviour and has to be put inside the scene because some constants rely on values set by Unity and thus need to be set in Awake(). This also means that the execution
    /// order for this script should be set before any other VERSE script.
    /// </summary>
    public class Constants : MonoBehaviour
    {
        [field: SerializeField]
        public static bool DEVELOPER_MODE { get; private set; } = false; // Enables features and scenes that should normally not be accessible

        [field: SerializeField]
        public static bool DEBUG_MODE { get; private set; } = false; // Disables restrictions put on the normal workflow (i.e. initializing and starting without participants)
                                                                    

        public static string VERSION_NUMBER = "2.0.0";


        // File paths
        public static string VERSE_PERSISTENT_DATA_PATH { get; private set; }

        public static string IMAGE_FOLDER_PATH { get; private set; }

        public static string DEBUG_LOG_PATH { get ; private set; }

        public static string EXPERIMENTS_LOG_PATH { get ; private set; }

        public static string CONFIG_PATH { get; private set; }



        // Timestamp formats
        public static string TIMESTAMP_FORMAT { get; private set; } = "yyyy-MM-dd HH:mm:ss";

        public static string TIMESTAMP_FORMAT_WITH_MS { get; private set; } = "yyyy-MM-dd HH:mm:ss.fff";

        public static string TIMESTAMP_FORMAT_FOR_FILE_NAMES { get; private set; } = TIMESTAMP_FORMAT.Replace(":","-").Replace(" ", "_");



        // User interface colors
        public static Color UI_COLOR_BLUE { get; private set; } = new Color(56f / 255f, 128f / 255f, 194f / 255f, 1f);

        public static Color UI_COLOR_LIGHT_GREY { get; private set; } = new Color(251f / 255f, 251f / 255f, 251f / 255f, 1f);

        public static Color UI_COLOR_GREY { get; private set; } = new Color(242f / 255f, 242f / 255f, 242f / 255f, 1f);

        public static Color SETTING_INACTIVE_INTERACTABLE_USER_INTERFACE_ELEMENT_COLOR { get; private set; } = new Color(56f / 255f, 128f / 255f, 194f / 255f, 0.75f);

        public static Color UI_COLOR_DARK_GREY { get; private set; } = new Color(233f / 255f, 233f / 255f, 233f / 255f, 1f);




        private void Awake()
        {
#if !UNITY_EDITOR && !DEVELOPMENT_BUILD
                VERSE.Constants.DEBUG_MODE = false;
                VERSE.Constants.DEVELOPER_MODE = false;
#endif

            //#if !DEVELOPMENT_BUILD && !UNITY_EDITOR
            //                VERSE.Constants.DEVELOPER_MODE = false;
            //#endif

            Debug.Log(VERSE.Constants.DEVELOPER_MODE);
            VERSE_PERSISTENT_DATA_PATH = Application.persistentDataPath;
            IMAGE_FOLDER_PATH = Path.Combine(VERSE_PERSISTENT_DATA_PATH, $"Images{Path.DirectorySeparatorChar}");
            DEBUG_LOG_PATH = Path.Combine(VERSE_PERSISTENT_DATA_PATH, $"Debug{Path.DirectorySeparatorChar}");
            EXPERIMENTS_LOG_PATH = Path.Combine(VERSE_PERSISTENT_DATA_PATH, $"Experiments{Path.DirectorySeparatorChar}");
            CONFIG_PATH = Path.Combine(VERSE_PERSISTENT_DATA_PATH, $"Config{Path.DirectorySeparatorChar}");
        }
    }
}

