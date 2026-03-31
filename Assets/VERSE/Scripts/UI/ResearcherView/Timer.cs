using TMPro;
using UnityEditor.XR;
using UnityEngine;


namespace VERSE 
{ 
    public class Timer : MonoBehaviour
    {
        [field: SerializeField]
        public TMP_Text Text { get; set; }

        bool timerStarted;
        double elapsedTime;


        public void StartTimer() 
        { 
            timerStarted = true;
        }


        public void StopTimer()
        {
            elapsedTime = 0;
            timerStarted = false;
            Text.text = "00:00:00";
        }


        public void SetVisible(bool visible) 
        { 
            transform.localScale = visible ? Vector3.one : Vector3.zero;
        }


        // Update is called once per frame
        void Update()
        {
            if (timerStarted) 
            {
                elapsedTime += Time.deltaTime;
                int hours = (int)(elapsedTime / 3600);
                int minutes = (int)(elapsedTime / 60);
                int seconds = (int)(elapsedTime % 60);

                Text.text = $"{hours.ToString("00")}:{minutes.ToString("00")}:{seconds.ToString("00")}";
            }
        }
    }
}