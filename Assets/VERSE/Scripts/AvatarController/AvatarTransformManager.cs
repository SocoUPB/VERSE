using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarTransformManager : MonoBehaviour
{
    public Transform leftEyeOrigin;
    public Transform rightEyeOrigin;

    public Transform leftEyeTarget;
    public Transform rightEyeTarget;


    public Transform[] leftHandFingerOrigins;
    public Transform[] rightHandFingerOrigins;
    public Transform[] leftHandFingerTargets;
    public Transform[] rightHandFingerTargets;

    // Update is called once per frame
    void Update()
    {
        leftEyeTarget.rotation = leftEyeOrigin.rotation;
        rightEyeTarget.rotation = rightEyeOrigin.rotation;

        for(int i = 0; i < 20; ++i)
        {
            leftHandFingerTargets[i].localPosition = leftHandFingerOrigins[i].localPosition;
            leftHandFingerTargets[i].localRotation = leftHandFingerOrigins[i].localRotation;

            rightHandFingerTargets[i].localPosition = rightHandFingerOrigins[i].localPosition;
            rightHandFingerTargets[i].localRotation = rightHandFingerOrigins[i].localRotation;
        }
    }
}
