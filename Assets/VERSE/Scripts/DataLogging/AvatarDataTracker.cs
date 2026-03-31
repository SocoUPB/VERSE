using System.Reflection;
using System.Text;
using System;
using UnityEngine;
using VERSE;
using Unity.VisualScripting;
using System.Linq;


public class AvatarDataTracker : MonoBehaviour
{
    [field: SerializeField]
    private AudioTracking AudioTracking { get; set; }

    [field: SerializeField]
    private EyeTracking EyeTracking { get; set; }

    [field: SerializeField]
    private FaceTracking FaceTracking { get; set; }

    [field: SerializeField]
    private BodyTracking BodyTracking { get; set; }


    public void GetTrackingData(TrackingData data) 
    {
        AudioTracking.GetAudioTrackingData(data);
        EyeTracking.GetEyeTrackingData(data);
        FaceTracking.GetFaceTrackingData(data);
        BodyTracking.GetBodyTrackingData(data);
    }


    public void VisualizeEyeTracking(bool visualizeEyeTracking, bool visualizeGazeTracking) 
    {
        EyeTracking.VisualizeEyeTracking(visualizeEyeTracking, visualizeGazeTracking);
    }


    public void VisualizeBodyTracking(bool visualize) 
    {
        BodyTracking.VisualizeBodyTracking(visualize);
    }
}


public class TrackingData: ITrackingData
{
    public string Identifier { get; set; }

    public AudioTrackingData AudioTrackingData  { get; set; }

    public EyeTrackingData EyeTrackingData { get; set; }

    public FaceTrackingData FaceTrackingData { get; set; }

    public BodyTrackingData BodyTrackingData { get; set; }
    
    public void ToString(StringBuilder sb) 
    { 
        sb.Append(Identifier);
        sb.Append(";");
        AudioTrackingData.ToString(sb);
        EyeTrackingData.ToString(sb);
        FaceTrackingData.ToString(sb);
        BodyTrackingData.ToString(sb);
    }


    public static string GetTrackingDataHeader()
    {   
        string dataTrackingHeader = "Identifier;";
        dataTrackingHeader += AudioTrackingData.GetTrackingDataHeader();
        dataTrackingHeader += EyeTrackingData.GetTrackingDataHeader();
        dataTrackingHeader += FaceTrackingData.GetTrackingDataHeader();
        dataTrackingHeader+= BodyTrackingData.GetTrackingDataHeader();
        return dataTrackingHeader;
    }



    /*
    public static string GetTrackingDataHeaderReflection() 
    {
        StringBuilder sb = new StringBuilder(2048);
        foreach (PropertyInfo prop in typeof(TrackingData).GetProperties())
        {
            Type propertyType = prop.GetAccessorType();

            if (propertyType.GetInterface("ITrackingData") != null)
            {
                foreach (PropertyInfo trackingDataProperty in propertyType.GetProperties())
                {
                    sb.Append(trackingDataProperty.Name);
                    sb.Append(";");
                }
            }
            else
            {
                sb.Append(prop.Name);
                sb.Append(";");
            }
        }
        return sb.ToString();
    }
    */
}


public interface ITrackingData
{
    public void ToString(StringBuilder sb);

    public static string GetTrackingDataHeader() => throw new NotImplementedException();
};