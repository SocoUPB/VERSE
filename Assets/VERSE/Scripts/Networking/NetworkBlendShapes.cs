using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;


namespace VERSE
{
    public class NetworkBlendShapes : NetworkBehaviour
    {
        [Networked, Capacity(53)]
        public NetworkArray<float> NetworkedBlendShapes => default;
        public SkinnedMeshRenderer skinnedMeshRenderer;

        public void Update()
        {
            
            if (HasStateAuthority)
            {
                for (int i = 0; i < skinnedMeshRenderer.sharedMesh.blendShapeCount; ++i)
                {
                    NetworkedBlendShapes.Set(i, skinnedMeshRenderer.GetBlendShapeWeight(i));
                }
            }
            else
            {
                for (int i = 0; i < skinnedMeshRenderer.sharedMesh.blendShapeCount; ++i)
                {     
                    skinnedMeshRenderer.SetBlendShapeWeight(i, NetworkedBlendShapes[i]);
                }
            }
        }
    }
}

