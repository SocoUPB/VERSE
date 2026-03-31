using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VERSE;

public class EyeTrackingTargetAvatar : EyeTrackingTarget
{
    [field: SerializeField]
    private NetworkAvatar NetworkAvatar { get; set; }

    // Start is called before the first frame update
    void Start()
    {
        if (string.IsNullOrEmpty(TrackingName))
        {
            TrackingName = NetworkAvatar.Username + "'s " + gameObject.name + "Give this object a TrackingName!";
        }
        else 
        {
            TrackingName = NetworkAvatar.Username + "'s " + TrackingName;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
