using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    [field: SerializeField]
    private bool Active { get; set; }

    [field: SerializeField]
    private TMP_Text FpsText { get; set; }

    [field: SerializeField]
    private float PollingTime { get; set; } = 1f;

    private int FrameCount { get; set; }
    private float SumTime { get; set; }


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Active = !Active;
            FpsText.text = string.Empty;
        } 
        if (Active)
        {
            if (SumTime >= PollingTime)
            {
                int FPS = Mathf.RoundToInt(FrameCount / SumTime);
                FpsText.text = FPS.ToString();

                FrameCount = 0;
                SumTime = 0f;
            }

            ++FrameCount;
            SumTime += Time.unscaledDeltaTime;
        }
    }
}
