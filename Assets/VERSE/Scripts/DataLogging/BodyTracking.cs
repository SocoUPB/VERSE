using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using VERSE;

namespace VERSE 
{ 
    public class BodyTracking : MonoBehaviour
    {

        [field: SerializeField]
        private NetworkAvatar NetworkAvatar { get; set; }


        public void VisualizeBodyTracking(bool visualize) 
        { 
            foreach(GameObject sphere in NetworkAvatar.AvatarData.BodyTrackingSpheres) 
            { 
                sphere.SetActive(visualize);
            }        
        }


        public void GetBodyTrackingData(TrackingData data) 
        {
            data.BodyTrackingData = new BodyTrackingData()
            {
                BodyX = NetworkAvatar.AvatarData.Transforms[0].position.x,
                BodyY = NetworkAvatar.AvatarData.Transforms[0].position.y,
                BodyZ = NetworkAvatar.AvatarData.Transforms[0].position.z,
                BodyRotX = NetworkAvatar.AvatarData.Transforms[0].rotation.eulerAngles.x,
                BodyRotY = NetworkAvatar.AvatarData.Transforms[0].rotation.eulerAngles.y,
                BodyRotZ = NetworkAvatar.AvatarData.Transforms[0].rotation.eulerAngles.z,

                HipsX = NetworkAvatar.AvatarData.Transforms[1].position.x,
                HipsY = NetworkAvatar.AvatarData.Transforms[1].position.y,
                HipsZ = NetworkAvatar.AvatarData.Transforms[1].position.z,
                HipsRotX = NetworkAvatar.AvatarData.Transforms[1].rotation.eulerAngles.x,
                HipsRotY = NetworkAvatar.AvatarData.Transforms[1].rotation.eulerAngles.y,
                HipsRotZ = NetworkAvatar.AvatarData.Transforms[1].rotation.eulerAngles.z,

                SpineX = NetworkAvatar.AvatarData.Transforms[2].position.x,
                SpineY = NetworkAvatar.AvatarData.Transforms[2].position.y,
                SpineZ = NetworkAvatar.AvatarData.Transforms[2].position.z,
                SpineRotX = NetworkAvatar.AvatarData.Transforms[2].rotation.eulerAngles.x,
                SpineRotY = NetworkAvatar.AvatarData.Transforms[2].rotation.eulerAngles.y,
                SpineRotZ = NetworkAvatar.AvatarData.Transforms[2].rotation.eulerAngles.z,

                Spine1X = NetworkAvatar.AvatarData.Transforms[3].position.x,
                Spine1Y = NetworkAvatar.AvatarData.Transforms[3].position.y,
                Spine1Z = NetworkAvatar.AvatarData.Transforms[3].position.z,
                Spine1RotX = NetworkAvatar.AvatarData.Transforms[3].rotation.eulerAngles.x,
                Spine1RotY = NetworkAvatar.AvatarData.Transforms[3].rotation.eulerAngles.y,
                Spine1RotZ = NetworkAvatar.AvatarData.Transforms[3].rotation.eulerAngles.z,

                Spine2X = NetworkAvatar.AvatarData.Transforms[4].position.x,
                Spine2Y = NetworkAvatar.AvatarData.Transforms[4].position.y,
                Spine2Z = NetworkAvatar.AvatarData.Transforms[4].position.z,
                Spine2RotX = NetworkAvatar.AvatarData.Transforms[4].rotation.eulerAngles.x,
                Spine2RotY = NetworkAvatar.AvatarData.Transforms[4].rotation.eulerAngles.y,
                Spine2RotZ = NetworkAvatar.AvatarData.Transforms[4].rotation.eulerAngles.z,

                NeckX = NetworkAvatar.AvatarData.Transforms[5].position.x,
                NeckY = NetworkAvatar.AvatarData.Transforms[5].position.y,
                NeckZ = NetworkAvatar.AvatarData.Transforms[5].position.z,
                NeckRotX = NetworkAvatar.AvatarData.Transforms[5].rotation.eulerAngles.x,
                NeckRotY = NetworkAvatar.AvatarData.Transforms[5].rotation.eulerAngles.y,
                NeckRotZ = NetworkAvatar.AvatarData.Transforms[5].rotation.eulerAngles.z,

                HeadX = NetworkAvatar.AvatarData.Transforms[6].position.x,
                HeadY = NetworkAvatar.AvatarData.Transforms[6].position.y,
                HeadZ = NetworkAvatar.AvatarData.Transforms[6].position.z,
                HeadRotX = NetworkAvatar.AvatarData.Transforms[6].rotation.eulerAngles.x,
                HeadRotY = NetworkAvatar.AvatarData.Transforms[6].rotation.eulerAngles.y,
                HeadRotZ = NetworkAvatar.AvatarData.Transforms[6].rotation.eulerAngles.z,

                // Z-value is the same offset that is on the VRIK targets. (y offset is not used as it then would be the same as VRIK targets)
                HeadCenterX = NetworkAvatar.CenterEyeForFollowView.position.x,
                HeadCenterY = NetworkAvatar.CenterEyeForFollowView.position.y,
                HeadCenterZ = NetworkAvatar.CenterEyeForFollowView.position.z - 0.09f,
                HeadCenterRotX = NetworkAvatar.CenterEyeForFollowView.rotation.eulerAngles.x,
                HeadCenterRotY = NetworkAvatar.CenterEyeForFollowView.rotation.eulerAngles.y,
                HeadCenterRotZ = NetworkAvatar.CenterEyeForFollowView.rotation.eulerAngles.z,

                LeftShoulderX = NetworkAvatar.AvatarData.Transforms[7].position.x,
                LeftShoulderY = NetworkAvatar.AvatarData.Transforms[7].position.y,
                LeftShoulderZ = NetworkAvatar.AvatarData.Transforms[7].position.z,
                LeftShoulderRotX = NetworkAvatar.AvatarData.Transforms[7].rotation.eulerAngles.x,
                LeftShoulderRotY = NetworkAvatar.AvatarData.Transforms[7].rotation.eulerAngles.y,
                LeftShoulderRotZ = NetworkAvatar.AvatarData.Transforms[7].rotation.eulerAngles.z,

                LeftArmX = NetworkAvatar.AvatarData.Transforms[8].position.x,
                LeftArmY = NetworkAvatar.AvatarData.Transforms[8].position.y,
                LeftArmZ = NetworkAvatar.AvatarData.Transforms[8].position.z,
                LeftArmRotX = NetworkAvatar.AvatarData.Transforms[8].rotation.eulerAngles.x,
                LeftArmRotY = NetworkAvatar.AvatarData.Transforms[8].rotation.eulerAngles.y,
                LeftArmRotZ = NetworkAvatar.AvatarData.Transforms[8].rotation.eulerAngles.z,

                LeftForeArmX = NetworkAvatar.AvatarData.Transforms[9].position.x,
                LeftForeArmY = NetworkAvatar.AvatarData.Transforms[9].position.y,
                LeftForeArmZ = NetworkAvatar.AvatarData.Transforms[9].position.z,
                LeftForeArmRotX = NetworkAvatar.AvatarData.Transforms[9].rotation.eulerAngles.x,
                LeftForeArmRotY = NetworkAvatar.AvatarData.Transforms[9].rotation.eulerAngles.y,
                LeftForeArmRotZ = NetworkAvatar.AvatarData.Transforms[9].rotation.eulerAngles.z,

                LeftHandX = NetworkAvatar.AvatarData.Transforms[10].position.x,
                LeftHandY = NetworkAvatar.AvatarData.Transforms[10].position.y,
                LeftHandZ = NetworkAvatar.AvatarData.Transforms[10].position.z,
                LeftHandRotX = NetworkAvatar.AvatarData.Transforms[10].rotation.eulerAngles.x,
                LeftHandRotY = NetworkAvatar.AvatarData.Transforms[10].rotation.eulerAngles.y,
                LeftHandRotZ = NetworkAvatar.AvatarData.Transforms[10].rotation.eulerAngles.z,

                /*
                LeftHandThumb1X = NetworkAvatar.AvatarData.Transforms[11].position.x,
                LeftHandThumb1Y = NetworkAvatar.AvatarData.Transforms[11].position.y,
                LeftHandThumb1Z = NetworkAvatar.AvatarData.Transforms[11].position.z,
                LeftHandThumb1RotX = NetworkAvatar.AvatarData.Transforms[11].rotation.eulerAngles.x,
                LeftHandThumb1RotY = NetworkAvatar.AvatarData.Transforms[11].rotation.eulerAngles.y,
                LeftHandThumb1RotZ = NetworkAvatar.AvatarData.Transforms[11].rotation.eulerAngles.z,

                LeftHandThumb2X = NetworkAvatar.AvatarData.Transforms[12].position.x,
                LeftHandThumb2Y = NetworkAvatar.AvatarData.Transforms[12].position.y,
                LeftHandThumb2Z = NetworkAvatar.AvatarData.Transforms[12].position.z,
                LeftHandThumb2RotX = NetworkAvatar.AvatarData.Transforms[12].rotation.eulerAngles.x,
                LeftHandThumb2RotY = NetworkAvatar.AvatarData.Transforms[12].rotation.eulerAngles.y,
                LeftHandThumb2RotZ = NetworkAvatar.AvatarData.Transforms[12].rotation.eulerAngles.z,

                LeftHandThumb3X = NetworkAvatar.AvatarData.Transforms[13].position.x,
                LeftHandThumb3Y = NetworkAvatar.AvatarData.Transforms[13].position.y,
                LeftHandThumb3Z = NetworkAvatar.AvatarData.Transforms[13].position.z,
                LeftHandThumb3RotX = NetworkAvatar.AvatarData.Transforms[13].rotation.eulerAngles.x,
                LeftHandThumb3RotY = NetworkAvatar.AvatarData.Transforms[13].rotation.eulerAngles.y,
                LeftHandThumb3RotZ = NetworkAvatar.AvatarData.Transforms[13].rotation.eulerAngles.z,

                LeftHandThumb4X = NetworkAvatar.AvatarData.Transforms[14].position.x,
                LeftHandThumb4Y = NetworkAvatar.AvatarData.Transforms[14].position.y,
                LeftHandThumb4Z = NetworkAvatar.AvatarData.Transforms[14].position.z,
                LeftHandThumb4RotX = NetworkAvatar.AvatarData.Transforms[14].rotation.eulerAngles.x,
                LeftHandThumb4RotY = NetworkAvatar.AvatarData.Transforms[14].rotation.eulerAngles.y,
                LeftHandThumb4RotZ = NetworkAvatar.AvatarData.Transforms[14].rotation.eulerAngles.z,

                LeftHandIndex1X = NetworkAvatar.AvatarData.Transforms[15].position.x,
                LeftHandIndex1Y = NetworkAvatar.AvatarData.Transforms[15].position.y,
                LeftHandIndex1Z = NetworkAvatar.AvatarData.Transforms[15].position.z,
                LeftHandIndex1RotX = NetworkAvatar.AvatarData.Transforms[15].rotation.eulerAngles.x,
                LeftHandIndex1RotY = NetworkAvatar.AvatarData.Transforms[15].rotation.eulerAngles.y,
                LeftHandIndex1RotZ = NetworkAvatar.AvatarData.Transforms[15].rotation.eulerAngles.z,

                LeftHandIndex2X = NetworkAvatar.AvatarData.Transforms[16].position.x,
                LeftHandIndex2Y = NetworkAvatar.AvatarData.Transforms[16].position.y,
                LeftHandIndex2Z = NetworkAvatar.AvatarData.Transforms[16].position.z,
                LeftHandIndex2RotX = NetworkAvatar.AvatarData.Transforms[16].rotation.eulerAngles.x,
                LeftHandIndex2RotY = NetworkAvatar.AvatarData.Transforms[16].rotation.eulerAngles.y,
                LeftHandIndex2RotZ = NetworkAvatar.AvatarData.Transforms[16].rotation.eulerAngles.z,

                LeftHandIndex3X = NetworkAvatar.AvatarData.Transforms[17].position.x,
                LeftHandIndex3Y = NetworkAvatar.AvatarData.Transforms[17].position.y,
                LeftHandIndex3Z = NetworkAvatar.AvatarData.Transforms[17].position.z,
                LeftHandIndex3RotX = NetworkAvatar.AvatarData.Transforms[17].rotation.eulerAngles.x,
                LeftHandIndex3RotY = NetworkAvatar.AvatarData.Transforms[17].rotation.eulerAngles.y,
                LeftHandIndex3RotZ = NetworkAvatar.AvatarData.Transforms[17].rotation.eulerAngles.z,

                LeftHandIndex4X = NetworkAvatar.AvatarData.Transforms[18].position.x,
                LeftHandIndex4Y = NetworkAvatar.AvatarData.Transforms[18].position.y,
                LeftHandIndex4Z = NetworkAvatar.AvatarData.Transforms[18].position.z,
                LeftHandIndex4RotX = NetworkAvatar.AvatarData.Transforms[18].rotation.eulerAngles.x,
                LeftHandIndex4RotY = NetworkAvatar.AvatarData.Transforms[18].rotation.eulerAngles.y,
                LeftHandIndex4RotZ = NetworkAvatar.AvatarData.Transforms[18].rotation.eulerAngles.z,

                LeftHandMiddle1X = NetworkAvatar.AvatarData.Transforms[19].position.x,
                LeftHandMiddle1Y = NetworkAvatar.AvatarData.Transforms[19].position.y,
                LeftHandMiddle1Z = NetworkAvatar.AvatarData.Transforms[19].position.z,
                LeftHandMiddle1RotX = NetworkAvatar.AvatarData.Transforms[19].rotation.eulerAngles.x,
                LeftHandMiddle1RotY = NetworkAvatar.AvatarData.Transforms[19].rotation.eulerAngles.y,
                LeftHandMiddle1RotZ = NetworkAvatar.AvatarData.Transforms[19].rotation.eulerAngles.z,

                LeftHandMiddle2X = NetworkAvatar.AvatarData.Transforms[20].position.x,
                LeftHandMiddle2Y = NetworkAvatar.AvatarData.Transforms[20].position.y,
                LeftHandMiddle2Z = NetworkAvatar.AvatarData.Transforms[20].position.z,
                LeftHandMiddle2RotX = NetworkAvatar.AvatarData.Transforms[20].rotation.eulerAngles.x,
                LeftHandMiddle2RotY = NetworkAvatar.AvatarData.Transforms[20].rotation.eulerAngles.y,
                LeftHandMiddle2RotZ = NetworkAvatar.AvatarData.Transforms[20].rotation.eulerAngles.z,

                LeftHandMiddle3X = NetworkAvatar.AvatarData.Transforms[21].position.x,
                LeftHandMiddle3Y = NetworkAvatar.AvatarData.Transforms[21].position.y,
                LeftHandMiddle3Z = NetworkAvatar.AvatarData.Transforms[21].position.z,
                LeftHandMiddle3RotX = NetworkAvatar.AvatarData.Transforms[21].rotation.eulerAngles.x,
                LeftHandMiddle3RotY = NetworkAvatar.AvatarData.Transforms[21].rotation.eulerAngles.y,
                LeftHandMiddle3RotZ = NetworkAvatar.AvatarData.Transforms[21].rotation.eulerAngles.z,

                LeftHandMiddle4X = NetworkAvatar.AvatarData.Transforms[22].position.x,
                LeftHandMiddle4Y = NetworkAvatar.AvatarData.Transforms[22].position.y,
                LeftHandMiddle4Z = NetworkAvatar.AvatarData.Transforms[22].position.z,
                LeftHandMiddle4RotX = NetworkAvatar.AvatarData.Transforms[22].rotation.eulerAngles.x,
                LeftHandMiddle4RotY = NetworkAvatar.AvatarData.Transforms[22].rotation.eulerAngles.y,
                LeftHandMiddle4RotZ = NetworkAvatar.AvatarData.Transforms[22].rotation.eulerAngles.z,

                LeftHandRing1X = NetworkAvatar.AvatarData.Transforms[23].position.x,
                LeftHandRing1Y = NetworkAvatar.AvatarData.Transforms[23].position.y,
                LeftHandRing1Z = NetworkAvatar.AvatarData.Transforms[23].position.z,
                LeftHandRing1RotX = NetworkAvatar.AvatarData.Transforms[23].rotation.eulerAngles.x,
                LeftHandRing1RotY = NetworkAvatar.AvatarData.Transforms[23].rotation.eulerAngles.y,
                LeftHandRing1RotZ = NetworkAvatar.AvatarData.Transforms[23].rotation.eulerAngles.z,

                LeftHandRing2X = NetworkAvatar.AvatarData.Transforms[24].position.x,
                LeftHandRing2Y = NetworkAvatar.AvatarData.Transforms[24].position.y,
                LeftHandRing2Z = NetworkAvatar.AvatarData.Transforms[24].position.z,
                LeftHandRing2RotX = NetworkAvatar.AvatarData.Transforms[24].rotation.eulerAngles.x,
                LeftHandRing2RotY = NetworkAvatar.AvatarData.Transforms[24].rotation.eulerAngles.y,
                LeftHandRing2RotZ = NetworkAvatar.AvatarData.Transforms[24].rotation.eulerAngles.z,

                LeftHandRing3X = NetworkAvatar.AvatarData.Transforms[25].position.x,
                LeftHandRing3Y = NetworkAvatar.AvatarData.Transforms[25].position.y,
                LeftHandRing3Z = NetworkAvatar.AvatarData.Transforms[25].position.z,
                LeftHandRing3RotX = NetworkAvatar.AvatarData.Transforms[25].rotation.eulerAngles.x,
                LeftHandRing3RotY = NetworkAvatar.AvatarData.Transforms[25].rotation.eulerAngles.y,
                LeftHandRing3RotZ = NetworkAvatar.AvatarData.Transforms[25].rotation.eulerAngles.z,

                LeftHandRing4X = NetworkAvatar.AvatarData.Transforms[26].position.x,
                LeftHandRing4Y = NetworkAvatar.AvatarData.Transforms[26].position.y,
                LeftHandRing4Z = NetworkAvatar.AvatarData.Transforms[26].position.z,
                LeftHandRing4RotX = NetworkAvatar.AvatarData.Transforms[26].rotation.eulerAngles.x,
                LeftHandRing4RotY = NetworkAvatar.AvatarData.Transforms[26].rotation.eulerAngles.y,
                LeftHandRing4RotZ = NetworkAvatar.AvatarData.Transforms[26].rotation.eulerAngles.z,

                LeftHandPinky1X = NetworkAvatar.AvatarData.Transforms[27].position.x,
                LeftHandPinky1Y = NetworkAvatar.AvatarData.Transforms[27].position.y,
                LeftHandPinky1Z = NetworkAvatar.AvatarData.Transforms[27].position.z,
                LeftHandPinky1RotX = NetworkAvatar.AvatarData.Transforms[27].rotation.eulerAngles.x,
                LeftHandPinky1RotY = NetworkAvatar.AvatarData.Transforms[27].rotation.eulerAngles.y,
                LeftHandPinky1RotZ = NetworkAvatar.AvatarData.Transforms[27].rotation.eulerAngles.z,

                LeftHandPinky2X = NetworkAvatar.AvatarData.Transforms[28].position.x,
                LeftHandPinky2Y = NetworkAvatar.AvatarData.Transforms[28].position.y,
                LeftHandPinky2Z = NetworkAvatar.AvatarData.Transforms[28].position.z,
                LeftHandPinky2RotX = NetworkAvatar.AvatarData.Transforms[28].rotation.eulerAngles.x,
                LeftHandPinky2RotY = NetworkAvatar.AvatarData.Transforms[28].rotation.eulerAngles.y,
                LeftHandPinky2RotZ = NetworkAvatar.AvatarData.Transforms[28].rotation.eulerAngles.z,

                LeftHandPinky3X = NetworkAvatar.AvatarData.Transforms[29].position.x,
                LeftHandPinky3Y = NetworkAvatar.AvatarData.Transforms[29].position.y,
                LeftHandPinky3Z = NetworkAvatar.AvatarData.Transforms[29].position.z,
                LeftHandPinky3RotX = NetworkAvatar.AvatarData.Transforms[29].rotation.eulerAngles.x,
                LeftHandPinky3RotY = NetworkAvatar.AvatarData.Transforms[29].rotation.eulerAngles.y,
                LeftHandPinky3RotZ = NetworkAvatar.AvatarData.Transforms[29].rotation.eulerAngles.z,

                LeftHandPinky4X = NetworkAvatar.AvatarData.Transforms[30].position.x,
                LeftHandPinky4Y = NetworkAvatar.AvatarData.Transforms[30].position.y,
                LeftHandPinky4Z = NetworkAvatar.AvatarData.Transforms[30].position.z,
                LeftHandPinky4RotX = NetworkAvatar.AvatarData.Transforms[30].rotation.eulerAngles.x,
                LeftHandPinky4RotY = NetworkAvatar.AvatarData.Transforms[30].rotation.eulerAngles.y,
                LeftHandPinky4RotZ = NetworkAvatar.AvatarData.Transforms[30].rotation.eulerAngles.z,
                */

                RightShoulderX = NetworkAvatar.AvatarData.Transforms[31].position.x,
                RightShoulderY = NetworkAvatar.AvatarData.Transforms[31].position.y,
                RightShoulderZ = NetworkAvatar.AvatarData.Transforms[31].position.z,
                RightShoulderRotX = NetworkAvatar.AvatarData.Transforms[31].rotation.eulerAngles.x,
                RightShoulderRotY = NetworkAvatar.AvatarData.Transforms[31].rotation.eulerAngles.y,
                RightShoulderRotZ = NetworkAvatar.AvatarData.Transforms[31].rotation.eulerAngles.z,

                RightArmX = NetworkAvatar.AvatarData.Transforms[32].position.x,
                RightArmY = NetworkAvatar.AvatarData.Transforms[32].position.y,
                RightArmZ = NetworkAvatar.AvatarData.Transforms[32].position.z,
                RightArmRotX = NetworkAvatar.AvatarData.Transforms[32].rotation.eulerAngles.x,
                RightArmRotY = NetworkAvatar.AvatarData.Transforms[32].rotation.eulerAngles.y,
                RightArmRotZ = NetworkAvatar.AvatarData.Transforms[32].rotation.eulerAngles.z,

                RightForeArmX = NetworkAvatar.AvatarData.Transforms[33].position.x,
                RightForeArmY = NetworkAvatar.AvatarData.Transforms[33].position.y,
                RightForeArmZ = NetworkAvatar.AvatarData.Transforms[33].position.z,
                RightForeArmRotX = NetworkAvatar.AvatarData.Transforms[33].rotation.eulerAngles.x,
                RightForeArmRotY = NetworkAvatar.AvatarData.Transforms[33].rotation.eulerAngles.y,
                RightForeArmRotZ = NetworkAvatar.AvatarData.Transforms[33].rotation.eulerAngles.z,

                RightHandX = NetworkAvatar.AvatarData.Transforms[34].position.x,
                RightHandY = NetworkAvatar.AvatarData.Transforms[34].position.y,
                RightHandZ = NetworkAvatar.AvatarData.Transforms[34].position.z,
                RightHandRotX = NetworkAvatar.AvatarData.Transforms[34].rotation.eulerAngles.x,
                RightHandRotY = NetworkAvatar.AvatarData.Transforms[34].rotation.eulerAngles.y,
                RightHandRotZ = NetworkAvatar.AvatarData.Transforms[34].rotation.eulerAngles.z,

                /*
                RightHandThumb1X = NetworkAvatar.AvatarData.Transforms[35].position.x,
                RightHandThumb1Y = NetworkAvatar.AvatarData.Transforms[35].position.y,
                RightHandThumb1Z = NetworkAvatar.AvatarData.Transforms[35].position.z,
                RightHandThumb1RotX = NetworkAvatar.AvatarData.Transforms[35].rotation.eulerAngles.x,
                RightHandThumb1RotY = NetworkAvatar.AvatarData.Transforms[35].rotation.eulerAngles.y,
                RightHandThumb1RotZ = NetworkAvatar.AvatarData.Transforms[35].rotation.eulerAngles.z,

                RightHandThumb2X = NetworkAvatar.AvatarData.Transforms[36].position.x,
                RightHandThumb2Y = NetworkAvatar.AvatarData.Transforms[36].position.y,
                RightHandThumb2Z = NetworkAvatar.AvatarData.Transforms[36].position.z,
                RightHandThumb2RotX = NetworkAvatar.AvatarData.Transforms[36].rotation.eulerAngles.x,
                RightHandThumb2RotY = NetworkAvatar.AvatarData.Transforms[36].rotation.eulerAngles.y,
                RightHandThumb2RotZ = NetworkAvatar.AvatarData.Transforms[36].rotation.eulerAngles.z,

                RightHandThumb3X = NetworkAvatar.AvatarData.Transforms[37].position.x,
                RightHandThumb3Y = NetworkAvatar.AvatarData.Transforms[37].position.y,
                RightHandThumb3Z = NetworkAvatar.AvatarData.Transforms[37].position.z,
                RightHandThumb3RotX = NetworkAvatar.AvatarData.Transforms[37].rotation.eulerAngles.x,
                RightHandThumb3RotY = NetworkAvatar.AvatarData.Transforms[37].rotation.eulerAngles.y,
                RightHandThumb3RotZ = NetworkAvatar.AvatarData.Transforms[37].rotation.eulerAngles.z,

                RightHandThumb4X = NetworkAvatar.AvatarData.Transforms[38].position.x,
                RightHandThumb4Y = NetworkAvatar.AvatarData.Transforms[38].position.y,
                RightHandThumb4Z = NetworkAvatar.AvatarData.Transforms[38].position.z,
                RightHandThumb4RotX = NetworkAvatar.AvatarData.Transforms[38].rotation.eulerAngles.x,
                RightHandThumb4RotY = NetworkAvatar.AvatarData.Transforms[38].rotation.eulerAngles.y,
                RightHandThumb4RotZ = NetworkAvatar.AvatarData.Transforms[38].rotation.eulerAngles.z,

                RightHandIndex1X = NetworkAvatar.AvatarData.Transforms[39].position.x,
                RightHandIndex1Y = NetworkAvatar.AvatarData.Transforms[39].position.y,
                RightHandIndex1Z = NetworkAvatar.AvatarData.Transforms[39].position.z,
                RightHandIndex1RotX = NetworkAvatar.AvatarData.Transforms[39].rotation.eulerAngles.x,
                RightHandIndex1RotY = NetworkAvatar.AvatarData.Transforms[39].rotation.eulerAngles.y,
                RightHandIndex1RotZ = NetworkAvatar.AvatarData.Transforms[39].rotation.eulerAngles.z,

                RightHandIndex2X = NetworkAvatar.AvatarData.Transforms[40].position.x,
                RightHandIndex2Y = NetworkAvatar.AvatarData.Transforms[40].position.y,
                RightHandIndex2Z = NetworkAvatar.AvatarData.Transforms[40].position.z,
                RightHandIndex2RotX = NetworkAvatar.AvatarData.Transforms[40].rotation.eulerAngles.x,
                RightHandIndex2RotY = NetworkAvatar.AvatarData.Transforms[40].rotation.eulerAngles.y,
                RightHandIndex2RotZ = NetworkAvatar.AvatarData.Transforms[40].rotation.eulerAngles.z,

                RightHandIndex3X = NetworkAvatar.AvatarData.Transforms[41].position.x,
                RightHandIndex3Y = NetworkAvatar.AvatarData.Transforms[41].position.y,
                RightHandIndex3Z = NetworkAvatar.AvatarData.Transforms[41].position.z,
                RightHandIndex3RotX = NetworkAvatar.AvatarData.Transforms[41].rotation.eulerAngles.x,
                RightHandIndex3RotY = NetworkAvatar.AvatarData.Transforms[41].rotation.eulerAngles.y,
                RightHandIndex3RotZ = NetworkAvatar.AvatarData.Transforms[41].rotation.eulerAngles.z,

                RightHandIndex4X = NetworkAvatar.AvatarData.Transforms[42].position.x,
                RightHandIndex4Y = NetworkAvatar.AvatarData.Transforms[42].position.y,
                RightHandIndex4Z = NetworkAvatar.AvatarData.Transforms[42].position.z,
                RightHandIndex4RotX = NetworkAvatar.AvatarData.Transforms[42].rotation.eulerAngles.x,
                RightHandIndex4RotY = NetworkAvatar.AvatarData.Transforms[42].rotation.eulerAngles.y,
                RightHandIndex4RotZ = NetworkAvatar.AvatarData.Transforms[42].rotation.eulerAngles.z,

                RightHandMiddle1X = NetworkAvatar.AvatarData.Transforms[43].position.x,
                RightHandMiddle1Y = NetworkAvatar.AvatarData.Transforms[43].position.y,
                RightHandMiddle1Z = NetworkAvatar.AvatarData.Transforms[43].position.z,
                RightHandMiddle1RotX = NetworkAvatar.AvatarData.Transforms[43].rotation.eulerAngles.x,
                RightHandMiddle1RotY = NetworkAvatar.AvatarData.Transforms[43].rotation.eulerAngles.y,
                RightHandMiddle1RotZ = NetworkAvatar.AvatarData.Transforms[43].rotation.eulerAngles.z,

                RightHandMiddle2X = NetworkAvatar.AvatarData.Transforms[44].position.x,
                RightHandMiddle2Y = NetworkAvatar.AvatarData.Transforms[44].position.y,
                RightHandMiddle2Z = NetworkAvatar.AvatarData.Transforms[44].position.z,
                RightHandMiddle2RotX = NetworkAvatar.AvatarData.Transforms[44].rotation.eulerAngles.x,
                RightHandMiddle2RotY = NetworkAvatar.AvatarData.Transforms[44].rotation.eulerAngles.y,
                RightHandMiddle2RotZ = NetworkAvatar.AvatarData.Transforms[44].rotation.eulerAngles.z,

                RightHandMiddle3X = NetworkAvatar.AvatarData.Transforms[45].position.x,
                RightHandMiddle3Y = NetworkAvatar.AvatarData.Transforms[45].position.y,
                RightHandMiddle3Z = NetworkAvatar.AvatarData.Transforms[45].position.z,
                RightHandMiddle3RotX = NetworkAvatar.AvatarData.Transforms[45].rotation.eulerAngles.x,
                RightHandMiddle3RotY = NetworkAvatar.AvatarData.Transforms[45].rotation.eulerAngles.y,
                RightHandMiddle3RotZ = NetworkAvatar.AvatarData.Transforms[45].rotation.eulerAngles.z,

                RightHandMiddle4X = NetworkAvatar.AvatarData.Transforms[46].position.x,
                RightHandMiddle4Y = NetworkAvatar.AvatarData.Transforms[46].position.y,
                RightHandMiddle4Z = NetworkAvatar.AvatarData.Transforms[46].position.z,
                RightHandMiddle4RotX = NetworkAvatar.AvatarData.Transforms[46].rotation.eulerAngles.x,
                RightHandMiddle4RotY = NetworkAvatar.AvatarData.Transforms[46].rotation.eulerAngles.y,
                RightHandMiddle4RotZ = NetworkAvatar.AvatarData.Transforms[46].rotation.eulerAngles.z,

                RightHandRing1X = NetworkAvatar.AvatarData.Transforms[47].position.x,
                RightHandRing1Y = NetworkAvatar.AvatarData.Transforms[47].position.y,
                RightHandRing1Z = NetworkAvatar.AvatarData.Transforms[47].position.z,
                RightHandRing1RotX = NetworkAvatar.AvatarData.Transforms[47].rotation.eulerAngles.x,
                RightHandRing1RotY = NetworkAvatar.AvatarData.Transforms[47].rotation.eulerAngles.y,
                RightHandRing1RotZ = NetworkAvatar.AvatarData.Transforms[47].rotation.eulerAngles.z,

                RightHandRing2X = NetworkAvatar.AvatarData.Transforms[48].position.x,
                RightHandRing2Y = NetworkAvatar.AvatarData.Transforms[48].position.y,
                RightHandRing2Z = NetworkAvatar.AvatarData.Transforms[48].position.z,
                RightHandRing2RotX = NetworkAvatar.AvatarData.Transforms[48].rotation.eulerAngles.x,
                RightHandRing2RotY = NetworkAvatar.AvatarData.Transforms[48].rotation.eulerAngles.y,
                RightHandRing2RotZ = NetworkAvatar.AvatarData.Transforms[48].rotation.eulerAngles.z,

                RightHandRing3X = NetworkAvatar.AvatarData.Transforms[49].position.x,
                RightHandRing3Y = NetworkAvatar.AvatarData.Transforms[49].position.y,
                RightHandRing3Z = NetworkAvatar.AvatarData.Transforms[49].position.z,
                RightHandRing3RotX = NetworkAvatar.AvatarData.Transforms[49].rotation.eulerAngles.x,
                RightHandRing3RotY = NetworkAvatar.AvatarData.Transforms[49].rotation.eulerAngles.y,
                RightHandRing3RotZ = NetworkAvatar.AvatarData.Transforms[49].rotation.eulerAngles.z,

                RightHandRing4X = NetworkAvatar.AvatarData.Transforms[50].position.x,
                RightHandRing4Y = NetworkAvatar.AvatarData.Transforms[50].position.y,
                RightHandRing4Z = NetworkAvatar.AvatarData.Transforms[50].position.z,
                RightHandRing4RotX = NetworkAvatar.AvatarData.Transforms[50].rotation.eulerAngles.x,
                RightHandRing4RotY = NetworkAvatar.AvatarData.Transforms[50].rotation.eulerAngles.y,
                RightHandRing4RotZ = NetworkAvatar.AvatarData.Transforms[50].rotation.eulerAngles.z,

                RightHandPinky1X = NetworkAvatar.AvatarData.Transforms[51].position.x,
                RightHandPinky1Y = NetworkAvatar.AvatarData.Transforms[51].position.y,
                RightHandPinky1Z = NetworkAvatar.AvatarData.Transforms[51].position.z,
                RightHandPinky1RotX = NetworkAvatar.AvatarData.Transforms[51].rotation.eulerAngles.x,
                RightHandPinky1RotY = NetworkAvatar.AvatarData.Transforms[51].rotation.eulerAngles.y,
                RightHandPinky1RotZ = NetworkAvatar.AvatarData.Transforms[51].rotation.eulerAngles.z,

                RightHandPinky2X = NetworkAvatar.AvatarData.Transforms[52].position.x,
                RightHandPinky2Y = NetworkAvatar.AvatarData.Transforms[52].position.y,
                RightHandPinky2Z = NetworkAvatar.AvatarData.Transforms[52].position.z,
                RightHandPinky2RotX = NetworkAvatar.AvatarData.Transforms[52].rotation.eulerAngles.x,
                RightHandPinky2RotY = NetworkAvatar.AvatarData.Transforms[52].rotation.eulerAngles.y,
                RightHandPinky2RotZ = NetworkAvatar.AvatarData.Transforms[52].rotation.eulerAngles.z,

                RightHandPinky3X = NetworkAvatar.AvatarData.Transforms[53].position.x,
                RightHandPinky3Y = NetworkAvatar.AvatarData.Transforms[53].position.y,
                RightHandPinky3Z = NetworkAvatar.AvatarData.Transforms[53].position.z,
                RightHandPinky3RotX = NetworkAvatar.AvatarData.Transforms[53].rotation.eulerAngles.x,
                RightHandPinky3RotY = NetworkAvatar.AvatarData.Transforms[53].rotation.eulerAngles.y,
                RightHandPinky3RotZ = NetworkAvatar.AvatarData.Transforms[53].rotation.eulerAngles.z,

                RightHandPinky4X = NetworkAvatar.AvatarData.Transforms[54].position.x,
                RightHandPinky4Y = NetworkAvatar.AvatarData.Transforms[54].position.y,
                RightHandPinky4Z = NetworkAvatar.AvatarData.Transforms[54].position.z,
                RightHandPinky4RotX = NetworkAvatar.AvatarData.Transforms[54].rotation.eulerAngles.x,
                RightHandPinky4RotY = NetworkAvatar.AvatarData.Transforms[54].rotation.eulerAngles.y,
                RightHandPinky4RotZ = NetworkAvatar.AvatarData.Transforms[54].rotation.eulerAngles.z,
                */

                /*
                LeftUpLegX = NetworkAvatar.AvatarData.Transforms[55].position.x,
                LeftUpLegY = NetworkAvatar.AvatarData.Transforms[55].position.y,
                LeftUpLegZ = NetworkAvatar.AvatarData.Transforms[55].position.z,
                LeftUpLegRotX = NetworkAvatar.AvatarData.Transforms[55].rotation.eulerAngles.x,
                LeftUpLegRotY = NetworkAvatar.AvatarData.Transforms[55].rotation.eulerAngles.y,
                LeftUpLegRotZ = NetworkAvatar.AvatarData.Transforms[55].rotation.eulerAngles.z,

                LeftLegX = NetworkAvatar.AvatarData.Transforms[56].position.x,
                LeftLegY = NetworkAvatar.AvatarData.Transforms[56].position.y,
                LeftLegZ = NetworkAvatar.AvatarData.Transforms[56].position.z,
                LeftLegRotX = NetworkAvatar.AvatarData.Transforms[56].rotation.eulerAngles.x,
                LeftLegRotY = NetworkAvatar.AvatarData.Transforms[56].rotation.eulerAngles.y,
                LeftLegRotZ = NetworkAvatar.AvatarData.Transforms[56].rotation.eulerAngles.z,

                LeftFootX = NetworkAvatar.AvatarData.Transforms[57].position.x,
                LeftFootY = NetworkAvatar.AvatarData.Transforms[57].position.y,
                LeftFootZ = NetworkAvatar.AvatarData.Transforms[57].position.z,
                LeftFootRotX = NetworkAvatar.AvatarData.Transforms[57].rotation.eulerAngles.x,
                LeftFootRotY = NetworkAvatar.AvatarData.Transforms[57].rotation.eulerAngles.y,
                LeftFootRotZ = NetworkAvatar.AvatarData.Transforms[57].rotation.eulerAngles.z,

                LeftToeBaseX = NetworkAvatar.AvatarData.Transforms[58].position.x,
                LeftToeBaseY = NetworkAvatar.AvatarData.Transforms[58].position.y,
                LeftToeBaseZ = NetworkAvatar.AvatarData.Transforms[58].position.z,
                LeftToeBaseRotX = NetworkAvatar.AvatarData.Transforms[58].rotation.eulerAngles.x,
                LeftToeBaseRotY = NetworkAvatar.AvatarData.Transforms[58].rotation.eulerAngles.y,
                LeftToeBaseRotZ = NetworkAvatar.AvatarData.Transforms[58].rotation.eulerAngles.z,

                LeftToe_EndX = NetworkAvatar.AvatarData.Transforms[59].position.x,
                LeftToe_EndY = NetworkAvatar.AvatarData.Transforms[59].position.y,
                LeftToe_EndZ = NetworkAvatar.AvatarData.Transforms[59].position.z,
                LeftToe_EndRotX = NetworkAvatar.AvatarData.Transforms[59].rotation.eulerAngles.x,
                LeftToe_EndRotY = NetworkAvatar.AvatarData.Transforms[59].rotation.eulerAngles.y,
                LeftToe_EndRotZ = NetworkAvatar.AvatarData.Transforms[59].rotation.eulerAngles.z,
                */

                /*
                RightUpLegX = NetworkAvatar.AvatarData.Transforms[60].position.x,
                RightUpLegY = NetworkAvatar.AvatarData.Transforms[60].position.y,
                RightUpLegZ = NetworkAvatar.AvatarData.Transforms[60].position.z,
                RightUpLegRotX = NetworkAvatar.AvatarData.Transforms[60].rotation.eulerAngles.x,
                RightUpLegRotY = NetworkAvatar.AvatarData.Transforms[60].rotation.eulerAngles.y,
                RightUpLegRotZ = NetworkAvatar.AvatarData.Transforms[60].rotation.eulerAngles.z,

                RightLegX = NetworkAvatar.AvatarData.Transforms[61].position.x,
                RightLegY = NetworkAvatar.AvatarData.Transforms[61].position.y,
                RightLegZ = NetworkAvatar.AvatarData.Transforms[61].position.z,
                RightLegRotX = NetworkAvatar.AvatarData.Transforms[61].rotation.eulerAngles.x,
                RightLegRotY = NetworkAvatar.AvatarData.Transforms[61].rotation.eulerAngles.y,
                RightLegRotZ = NetworkAvatar.AvatarData.Transforms[61].rotation.eulerAngles.z,

                RightFootX = NetworkAvatar.AvatarData.Transforms[62].position.x,
                RightFootY = NetworkAvatar.AvatarData.Transforms[62].position.y,
                RightFootZ = NetworkAvatar.AvatarData.Transforms[62].position.z,
                RightFootRotX = NetworkAvatar.AvatarData.Transforms[62].rotation.eulerAngles.x,
                RightFootRotY = NetworkAvatar.AvatarData.Transforms[62].rotation.eulerAngles.y,
                RightFootRotZ = NetworkAvatar.AvatarData.Transforms[62].rotation.eulerAngles.z,

                RightToeBaseX = NetworkAvatar.AvatarData.Transforms[63].position.x,
                RightToeBaseY = NetworkAvatar.AvatarData.Transforms[63].position.y,
                RightToeBaseZ = NetworkAvatar.AvatarData.Transforms[63].position.z,
                RightToeBaseRotX = NetworkAvatar.AvatarData.Transforms[63].rotation.eulerAngles.x,
                RightToeBaseRotY = NetworkAvatar.AvatarData.Transforms[63].rotation.eulerAngles.y,
                RightToeBaseRotZ = NetworkAvatar.AvatarData.Transforms[63].rotation.eulerAngles.z,

                RightToe_EndX = NetworkAvatar.AvatarData.Transforms[64].position.x,
                RightToe_EndY = NetworkAvatar.AvatarData.Transforms[64].position.y,
                RightToe_EndZ = NetworkAvatar.AvatarData.Transforms[64].position.z,
                RightToe_EndRotX = NetworkAvatar.AvatarData.Transforms[64].rotation.eulerAngles.x,
                RightToe_EndRotY = NetworkAvatar.AvatarData.Transforms[64].rotation.eulerAngles.y,
                RightToe_EndRotZ = NetworkAvatar.AvatarData.Transforms[64].rotation.eulerAngles.z,
                */
            };
        }
    }


    public struct BodyTrackingData : ITrackingData 
    {
        public float BodyX { get; init; }
        public float BodyY { get; init; }
        public float BodyZ { get; init; }

        public float BodyRotX { get; init; }
        public float BodyRotY { get; init; }
        public float BodyRotZ { get; init; }

        public float HipsX { get; init; }
        public float HipsY { get; init; }
        public float HipsZ { get; init; }
        public float HipsRotX { get; init; }
        public float HipsRotY { get; init; }
        public float HipsRotZ { get; init; }

        public float SpineX { get; init; }
        public float SpineY { get; init; }
        public float SpineZ { get; init; }
        public float SpineRotX { get; init; }
        public float SpineRotY { get; init; }
        public float SpineRotZ { get; init; }

        public float Spine1X { get; init; }
        public float Spine1Y { get; init; }
        public float Spine1Z { get; init; }
        public float Spine1RotX { get; init; }
        public float Spine1RotY { get; init; }
        public float Spine1RotZ { get; init; }

        public float Spine2X { get; init; }
        public float Spine2Y { get; init; }
        public float Spine2Z { get; init; }
        public float Spine2RotX { get; init; }
        public float Spine2RotY { get; init; }
        public float Spine2RotZ { get; init; }

        public float NeckX { get; init; }
        public float NeckY { get; init; }
        public float NeckZ { get; init; }
        public float NeckRotX { get; init; }
        public float NeckRotY { get; init; }
        public float NeckRotZ { get; init; }

        public float HeadX { get; init; }
        public float HeadY { get; init; }
        public float HeadZ { get; init; }
        public float HeadRotX { get; init; }
        public float HeadRotY { get; init; }
        public float HeadRotZ { get; init; }

        public float HeadCenterX { get; init; }
        public float HeadCenterY { get; init; }
        public float HeadCenterZ { get; init; }
        public float HeadCenterRotX { get; init; }
        public float HeadCenterRotY { get; init; }
        public float HeadCenterRotZ { get; init; }

        public float LeftShoulderX { get; init; }
        public float LeftShoulderY { get; init; }
        public float LeftShoulderZ { get; init; }
        public float LeftShoulderRotX { get; init; }
        public float LeftShoulderRotY { get; init; }
        public float LeftShoulderRotZ { get; init; }

        public float LeftArmX { get; init; }
        public float LeftArmY { get; init; }
        public float LeftArmZ { get; init; }
        public float LeftArmRotX { get; init; }
        public float LeftArmRotY { get; init; }
        public float LeftArmRotZ { get; init; }

        public float LeftForeArmX { get; init; }
        public float LeftForeArmY { get; init; }
        public float LeftForeArmZ { get; init; }
        public float LeftForeArmRotX { get; init; }
        public float LeftForeArmRotY { get; init; }
        public float LeftForeArmRotZ { get; init; }

        public float LeftHandX { get; init; }
        public float LeftHandY { get; init; }
        public float LeftHandZ { get; init; }
        public float LeftHandRotX { get; init; }
        public float LeftHandRotY { get; init; }
        public float LeftHandRotZ { get; init; }

        /*
        public float LeftHandThumb1X { get; init; }
        public float LeftHandThumb1Y { get; init; }
        public float LeftHandThumb1Z { get; init; }
        public float LeftHandThumb1RotX { get; init; }
        public float LeftHandThumb1RotY { get; init; }
        public float LeftHandThumb1RotZ { get; init; }

        public float LeftHandThumb2X { get; init; }
        public float LeftHandThumb2Y { get; init; }
        public float LeftHandThumb2Z { get; init; }
        public float LeftHandThumb2RotX { get; init; }
        public float LeftHandThumb2RotY { get; init; }
        public float LeftHandThumb2RotZ { get; init; }

        public float LeftHandThumb3X { get; init; }
        public float LeftHandThumb3Y { get; init; }
        public float LeftHandThumb3Z { get; init; }
        public float LeftHandThumb3RotX { get; init; }
        public float LeftHandThumb3RotY { get; init; }
        public float LeftHandThumb3RotZ { get; init; }

        public float LeftHandThumb4X { get; init; }
        public float LeftHandThumb4Y { get; init; }
        public float LeftHandThumb4Z { get; init; }
        public float LeftHandThumb4RotX { get; init; }
        public float LeftHandThumb4RotY { get; init; }
        public float LeftHandThumb4RotZ { get; init; }

        public float LeftHandIndex1X { get; init; }
        public float LeftHandIndex1Y { get; init; }
        public float LeftHandIndex1Z { get; init; }
        public float LeftHandIndex1RotX { get; init; }
        public float LeftHandIndex1RotY { get; init; }
        public float LeftHandIndex1RotZ { get; init; }

        public float LeftHandIndex2X { get; init; }
        public float LeftHandIndex2Y { get; init; }
        public float LeftHandIndex2Z { get; init; }
        public float LeftHandIndex2RotX { get; init; }
        public float LeftHandIndex2RotY { get; init; }
        public float LeftHandIndex2RotZ { get; init; }

        public float LeftHandIndex3X { get; init; }
        public float LeftHandIndex3Y { get; init; }
        public float LeftHandIndex3Z { get; init; }
        public float LeftHandIndex3RotX { get; init; }
        public float LeftHandIndex3RotY { get; init; }
        public float LeftHandIndex3RotZ { get; init; }

        public float LeftHandIndex4X { get; init; }
        public float LeftHandIndex4Y { get; init; }
        public float LeftHandIndex4Z { get; init; }
        public float LeftHandIndex4RotX { get; init; }
        public float LeftHandIndex4RotY { get; init; }
        public float LeftHandIndex4RotZ { get; init; }

        public float LeftHandMiddle1X { get; init; }
        public float LeftHandMiddle1Y { get; init; }
        public float LeftHandMiddle1Z { get; init; }
        public float LeftHandMiddle1RotX { get; init; }
        public float LeftHandMiddle1RotY { get; init; }
        public float LeftHandMiddle1RotZ { get; init; }

        public float LeftHandMiddle2X { get; init; }
        public float LeftHandMiddle2Y { get; init; }
        public float LeftHandMiddle2Z { get; init; }
        public float LeftHandMiddle2RotX { get; init; }
        public float LeftHandMiddle2RotY { get; init; }
        public float LeftHandMiddle2RotZ { get; init; }

        public float LeftHandMiddle3X { get; init; }
        public float LeftHandMiddle3Y { get; init; }
        public float LeftHandMiddle3Z { get; init; }
        public float LeftHandMiddle3RotX { get; init; }
        public float LeftHandMiddle3RotY { get; init; }
        public float LeftHandMiddle3RotZ { get; init; }

        public float LeftHandMiddle4X { get; init; }
        public float LeftHandMiddle4Y { get; init; }
        public float LeftHandMiddle4Z { get; init; }
        public float LeftHandMiddle4RotX { get; init; }
        public float LeftHandMiddle4RotY { get; init; }
        public float LeftHandMiddle4RotZ { get; init; }

        public float LeftHandRing1X { get; init; }
        public float LeftHandRing1Y { get; init; }
        public float LeftHandRing1Z { get; init; }
        public float LeftHandRing1RotX { get; init; }
        public float LeftHandRing1RotY { get; init; }
        public float LeftHandRing1RotZ { get; init; }

        public float LeftHandRing2X { get; init; }
        public float LeftHandRing2Y { get; init; }
        public float LeftHandRing2Z { get; init; }
        public float LeftHandRing2RotX { get; init; }
        public float LeftHandRing2RotY { get; init; }
        public float LeftHandRing2RotZ { get; init; }

        public float LeftHandRing3X { get; init; }
        public float LeftHandRing3Y { get; init; }
        public float LeftHandRing3Z { get; init; }
        public float LeftHandRing3RotX { get; init; }
        public float LeftHandRing3RotY { get; init; }
        public float LeftHandRing3RotZ { get; init; }

        public float LeftHandRing4X { get; init; }
        public float LeftHandRing4Y { get; init; }
        public float LeftHandRing4Z { get; init; }
        public float LeftHandRing4RotX { get; init; }
        public float LeftHandRing4RotY { get; init; }
        public float LeftHandRing4RotZ { get; init; }

        public float LeftHandPinky1X { get; init; }
        public float LeftHandPinky1Y { get; init; }
        public float LeftHandPinky1Z { get; init; }
        public float LeftHandPinky1RotX { get; init; }
        public float LeftHandPinky1RotY { get; init; }
        public float LeftHandPinky1RotZ { get; init; }

        public float LeftHandPinky2X { get; init; }
        public float LeftHandPinky2Y { get; init; }
        public float LeftHandPinky2Z { get; init; }
        public float LeftHandPinky2RotX { get; init; }
        public float LeftHandPinky2RotY { get; init; }
        public float LeftHandPinky2RotZ { get; init; }

        public float LeftHandPinky3X { get; init; }
        public float LeftHandPinky3Y { get; init; }
        public float LeftHandPinky3Z { get; init; }
        public float LeftHandPinky3RotX { get; init; }
        public float LeftHandPinky3RotY { get; init; }
        public float LeftHandPinky3RotZ { get; init; }

        public float LeftHandPinky4X { get; init; }
        public float LeftHandPinky4Y { get; init; }
        public float LeftHandPinky4Z { get; init; }
        public float LeftHandPinky4RotX { get; init; }
        public float LeftHandPinky4RotY { get; init; }
        public float LeftHandPinky4RotZ { get; init; }
        */

        public float RightShoulderX { get; init; }
        public float RightShoulderY { get; init; }
        public float RightShoulderZ { get; init; }
        public float RightShoulderRotX { get; init; }
        public float RightShoulderRotY { get; init; }
        public float RightShoulderRotZ { get; init; }

        public float RightArmX { get; init; }
        public float RightArmY { get; init; }
        public float RightArmZ { get; init; }
        public float RightArmRotX { get; init; }
        public float RightArmRotY { get; init; }
        public float RightArmRotZ { get; init; }

        public float RightForeArmX { get; init; }
        public float RightForeArmY { get; init; }
        public float RightForeArmZ { get; init; }
        public float RightForeArmRotX { get; init; }
        public float RightForeArmRotY { get; init; }
        public float RightForeArmRotZ { get; init; }

        public float RightHandX { get; init; }
        public float RightHandY { get; init; }
        public float RightHandZ { get; init; }
        public float RightHandRotX { get; init; }
        public float RightHandRotY { get; init; }
        public float RightHandRotZ { get; init; }

        /*
        public float RightHandThumb1X { get; init; }
        public float RightHandThumb1Y { get; init; }
        public float RightHandThumb1Z { get; init; }
        public float RightHandThumb1RotX { get; init; }
        public float RightHandThumb1RotY { get; init; }
        public float RightHandThumb1RotZ { get; init; }

        public float RightHandThumb2X { get; init; }
        public float RightHandThumb2Y { get; init; }
        public float RightHandThumb2Z { get; init; }
        public float RightHandThumb2RotX { get; init; }
        public float RightHandThumb2RotY { get; init; }
        public float RightHandThumb2RotZ { get; init; }

        public float RightHandThumb3X { get; init; }
        public float RightHandThumb3Y { get; init; }
        public float RightHandThumb3Z { get; init; }
        public float RightHandThumb3RotX { get; init; }
        public float RightHandThumb3RotY { get; init; }
        public float RightHandThumb3RotZ { get; init; }

        public float RightHandThumb4X { get; init; }
        public float RightHandThumb4Y { get; init; }
        public float RightHandThumb4Z { get; init; }
        public float RightHandThumb4RotX { get; init; }
        public float RightHandThumb4RotY { get; init; }
        public float RightHandThumb4RotZ { get; init; }

        public float RightHandIndex1X { get; init; }
        public float RightHandIndex1Y { get; init; }
        public float RightHandIndex1Z { get; init; }
        public float RightHandIndex1RotX { get; init; }
        public float RightHandIndex1RotY { get; init; }
        public float RightHandIndex1RotZ { get; init; }

        public float RightHandIndex2X { get; init; }
        public float RightHandIndex2Y { get; init; }
        public float RightHandIndex2Z { get; init; }
        public float RightHandIndex2RotX { get; init; }
        public float RightHandIndex2RotY { get; init; }
        public float RightHandIndex2RotZ { get; init; }

        public float RightHandIndex3X { get; init; }
        public float RightHandIndex3Y { get; init; }
        public float RightHandIndex3Z { get; init; }
        public float RightHandIndex3RotX { get; init; }
        public float RightHandIndex3RotY { get; init; }
        public float RightHandIndex3RotZ { get; init; }

        public float RightHandIndex4X { get; init; }
        public float RightHandIndex4Y { get; init; }
        public float RightHandIndex4Z { get; init; }
        public float RightHandIndex4RotX { get; init; }
        public float RightHandIndex4RotY { get; init; }
        public float RightHandIndex4RotZ { get; init; }

        public float RightHandMiddle1X { get; init; }
        public float RightHandMiddle1Y { get; init; }
        public float RightHandMiddle1Z { get; init; }
        public float RightHandMiddle1RotX { get; init; }
        public float RightHandMiddle1RotY { get; init; }
        public float RightHandMiddle1RotZ { get; init; }

        public float RightHandMiddle2X { get; init; }
        public float RightHandMiddle2Y { get; init; }
        public float RightHandMiddle2Z { get; init; }
        public float RightHandMiddle2RotX { get; init; }
        public float RightHandMiddle2RotY { get; init; }
        public float RightHandMiddle2RotZ { get; init; }

        public float RightHandMiddle3X { get; init; }
        public float RightHandMiddle3Y { get; init; }
        public float RightHandMiddle3Z { get; init; }
        public float RightHandMiddle3RotX { get; init; }
        public float RightHandMiddle3RotY { get; init; }
        public float RightHandMiddle3RotZ { get; init; }

        public float RightHandMiddle4X { get; init; }
        public float RightHandMiddle4Y { get; init; }
        public float RightHandMiddle4Z { get; init; }
        public float RightHandMiddle4RotX { get; init; }
        public float RightHandMiddle4RotY { get; init; }
        public float RightHandMiddle4RotZ { get; init; }

        public float RightHandRing1X { get; init; }
        public float RightHandRing1Y { get; init; }
        public float RightHandRing1Z { get; init; }
        public float RightHandRing1RotX { get; init; }
        public float RightHandRing1RotY { get; init; }
        public float RightHandRing1RotZ { get; init; }

        public float RightHandRing2X { get; init; }
        public float RightHandRing2Y { get; init; }
        public float RightHandRing2Z { get; init; }
        public float RightHandRing2RotX { get; init; }
        public float RightHandRing2RotY { get; init; }
        public float RightHandRing2RotZ { get; init; }

        public float RightHandRing3X { get; init; }
        public float RightHandRing3Y { get; init; }
        public float RightHandRing3Z { get; init; }
        public float RightHandRing3RotX { get; init; }
        public float RightHandRing3RotY { get; init; }
        public float RightHandRing3RotZ { get; init; }

        public float RightHandRing4X { get; init; }
        public float RightHandRing4Y { get; init; }
        public float RightHandRing4Z { get; init; }
        public float RightHandRing4RotX { get; init; }
        public float RightHandRing4RotY { get; init; }
        public float RightHandRing4RotZ { get; init; }

        public float RightHandPinky1X { get; init; }
        public float RightHandPinky1Y { get; init; }
        public float RightHandPinky1Z { get; init; }
        public float RightHandPinky1RotX { get; init; }
        public float RightHandPinky1RotY { get; init; }
        public float RightHandPinky1RotZ { get; init; }

        public float RightHandPinky2X { get; init; }
        public float RightHandPinky2Y { get; init; }
        public float RightHandPinky2Z { get; init; }
        public float RightHandPinky2RotX { get; init; }
        public float RightHandPinky2RotY { get; init; }
        public float RightHandPinky2RotZ { get; init; }

        public float RightHandPinky3X { get; init; }
        public float RightHandPinky3Y { get; init; }
        public float RightHandPinky3Z { get; init; }
        public float RightHandPinky3RotX { get; init; }
        public float RightHandPinky3RotY { get; init; }
        public float RightHandPinky3RotZ { get; init; }

        public float RightHandPinky4X { get; init; }
        public float RightHandPinky4Y { get; init; }
        public float RightHandPinky4Z { get; init; }
        public float RightHandPinky4RotX { get; init; }
        public float RightHandPinky4RotY { get; init; }
        public float RightHandPinky4RotZ { get; init; }
        */

        /*
        public float LeftUpLegX { get; init; }
        public float LeftUpLegY { get; init; }
        public float LeftUpLegZ { get; init; }
        public float LeftUpLegRotX { get; init; }
        public float LeftUpLegRotY { get; init; }
        public float LeftUpLegRotZ { get; init; }

        public float LeftLegX { get; init; }
        public float LeftLegY { get; init; }
        public float LeftLegZ { get; init; }
        public float LeftLegRotX { get; init; }
        public float LeftLegRotY { get; init; }
        public float LeftLegRotZ { get; init; }

        public float LeftFootX { get; init; }
        public float LeftFootY { get; init; }
        public float LeftFootZ { get; init; }
        public float LeftFootRotX { get; init; }
        public float LeftFootRotY { get; init; }
        public float LeftFootRotZ { get; init; }

        public float LeftToeBaseX { get; init; }
        public float LeftToeBaseY { get; init; }
        public float LeftToeBaseZ { get; init; }
        public float LeftToeBaseRotX { get; init; }
        public float LeftToeBaseRotY { get; init; }
        public float LeftToeBaseRotZ { get; init; }

        public float LeftToe_EndX { get; init; }
        public float LeftToe_EndY { get; init; }
        public float LeftToe_EndZ { get; init; }
        public float LeftToe_EndRotX { get; init; }
        public float LeftToe_EndRotY { get; init; }
        public float LeftToe_EndRotZ { get; init; }
        */
        
        /*
        public float RightUpLegX { get; init; }
        public float RightUpLegY { get; init; }
        public float RightUpLegZ { get; init; }
        public float RightUpLegRotX { get; init; }
        public float RightUpLegRotY { get; init; }
        public float RightUpLegRotZ { get; init; }

        public float RightLegX { get; init; }
        public float RightLegY { get; init; }
        public float RightLegZ { get; init; }
        public float RightLegRotX { get; init; }
        public float RightLegRotY { get; init; }
        public float RightLegRotZ { get; init; }

        public float RightFootX { get; init; }
        public float RightFootY { get; init; }
        public float RightFootZ { get; init; }
        public float RightFootRotX { get; init; }
        public float RightFootRotY { get; init; }
        public float RightFootRotZ { get; init; }

        public float RightToeBaseX { get; init; }
        public float RightToeBaseY { get; init; }
        public float RightToeBaseZ { get; init; }
        public float RightToeBaseRotX { get; init; }
        public float RightToeBaseRotY { get; init; }
        public float RightToeBaseRotZ { get; init; }

        public float RightToe_EndX { get; init; }
        public float RightToe_EndY { get; init; }
        public float RightToe_EndZ { get; init; }
        public float RightToe_EndRotX { get; init; }
        public float RightToe_EndRotY { get; init; }
        public float RightToe_EndRotZ { get; init; }
        */


        public void ToString(StringBuilder sb)
        {
            foreach (System.Reflection.PropertyInfo prop in this.GetType().GetProperties())
            {
                sb.Append(prop.GetValue(this));
                sb.Append(";");
            }
        }

        public static string GetTrackingDataHeader()
        {
            string header = new string("");
            foreach (PropertyInfo trackingDataProperty in typeof(BodyTrackingData).GetProperties())
            {
                header += (trackingDataProperty.Name);
                header += (";");
            }
            return header;
        }
    }
}

