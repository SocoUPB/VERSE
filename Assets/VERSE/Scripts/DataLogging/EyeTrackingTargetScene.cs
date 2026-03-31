using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VERSE
{
    public enum Owner 
    { 
        None,
        ParticipantOne,
        ParticipantTwo,
        ParticipantThree,
        ParticipantFour,
        ParticipantFive,
        ParticipantSix,
        ParticipantSeven,
        ParticipantEight,
        ParticipantNine,
    }


    public class EyeTrackingTargetScene : EyeTrackingTarget
    {
        [field: SerializeField]
        public Owner Owner { get; private set; }

        // Start is called before the first frame update
        void Start()
        {

        }
    }
}
