using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VERSE { 

    public class ToggleBehaviour : MonoBehaviour
    {
        [field: SerializeField]
        private Toggle Toggle { get; set; }

        [field: SerializeField]
        private Image BackgroundImage { get ; set; }

        [field: SerializeField]
        public TMP_Text Label { get; set; }


        // Start is called before the first frame update
        void Start()
        {
                ChangeColour();
        }


        public void ChangeColour() 
        {
            if (Toggle.isOn)
            { 
                BackgroundImage.color = Constants.UI_COLOR_BLUE;
                Label.color = Color.white;
            }
            else 
            {
                BackgroundImage.color = Constants.UI_COLOR_DARK_GREY;
                Label.color = Color.black;
            }
        }  


    }
}