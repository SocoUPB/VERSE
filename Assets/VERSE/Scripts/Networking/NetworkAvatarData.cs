using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VERSE
{
    public class NetworkAvatarData : MonoBehaviour
    {
        [field: SerializeField]
        public SkinnedMeshRenderer MeshRenderer { get; private set; }

        [field: SerializeField]
        public Transform[] Transforms { get; private set; }

        //To make it easier, instead of using Transforms[8] and Transforms[9]
        [field: SerializeField]
        public Transform LeftEye { get; private set; }

        [field: SerializeField]
        public Transform RightEye { get; private set; }

        [field: SerializeField]
        public GameObject[] BodyTrackingSpheres { get; private set; }
    }
}
