using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VERSE
{
    public class AvatarData : MonoBehaviour
    {
        [field: SerializeField]
        public SkinnedMeshRenderer MeshRenderer { get; private set; }

        [field: SerializeField]
        public Transform[] Transforms { get; private set; }
    }
}
