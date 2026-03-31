using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VERSE 
{
    public abstract class  EyeTrackingTarget : MonoBehaviour
    {
        [field: SerializeField]
        public virtual string TrackingName { get; set; }

        // Start is called before the first frame update
        void Start()
        {
            if (string.IsNullOrEmpty(TrackingName))
            {
                TrackingName = gameObject.name + "Give this object a TrackingName!";
            }
        }
    }
}


