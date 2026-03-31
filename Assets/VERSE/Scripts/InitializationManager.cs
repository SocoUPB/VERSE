using System.Collections;
using System.Collections.Generic;
using System.IO;
using GLTFast.Materials;
using UnityEditor;
using UnityEngine;


public class InitializationManager : MonoBehaviour
{


 

    // Start is called before the first frame update
    void Start()
    {
        if (!Directory.Exists(VERSE.Constants.IMAGE_FOLDER_PATH))
        {
            Directory.CreateDirectory(VERSE.Constants.IMAGE_FOLDER_PATH);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
