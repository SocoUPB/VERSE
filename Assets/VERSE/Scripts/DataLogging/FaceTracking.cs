using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace VERSE 
{ 
    public class FaceTracking : MonoBehaviour
    {
        [field: SerializeField]
        private NetworkAvatar NetworkAvatar { get; set; }

        public void GetFaceTrackingData(TrackingData data) 
        {
            data.FaceTrackingData = new FaceTrackingData() 
            {
                MouthOpen = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(0),
                BrowDownLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(1),
                BrowDownRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(2),
                BrowInnerUp = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(3),
                BrowOuterUpLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(4),
                BrowOuterUpRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(5),
                EyeSquintLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(6),
                EyeSquintRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(7),
                EyeWideLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(8),
                EyeWideRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(9),
                JawForward = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(10),
                JawLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(11),
                JawRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(12),
                MouthFrownLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(13),
                MouthFrownRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(14),
                MouthPucker = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(15),
                MouthShrugLower = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(16),
                MouthShrugUpper = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(17),
                NoseSneerLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(18),
                NoseSneerRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(19),
                MouthLowerDownLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(20),
                MouthLowerDownRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(21),
                MouthLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(22),
                MouthRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(23),
                EyeLookDownLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(24),
                EyeLookDownRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(25),
                EyeLookUpLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(26),
                EyeLookUpRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(27),
                EyeLookInLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(28),
                EyeLookInRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(29),
                EyeLookOutLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(30),
                EyeLookOutRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(31),
                CheekPuff = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(32),
                CheekSquintLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(33),
                CheekSquintRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(34),
                JawOpen = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(35),
                MouthClose = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(36),
                MouthFunnel = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(37),
                MouthDimpleLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(38),
                MouthDimpleRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(39),
                MouthStretchLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(40),
                MouthStretchRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(41),
                MouthRollLower = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(42),
                MouthRollUpper = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(43),
                MouthPressLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(44),
                MouthPressRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(45),
                MouthUpperUpLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(46),
                MouthUpperUpRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(47),
                MouthSmileLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(48),
                MouthSmileRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(49),
                TongueOut = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(50),
                EyeBlinkLeft = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(51),
                EyeBlinkRight = NetworkAvatar.AvatarData.MeshRenderer.GetBlendShapeWeight(52),
            };
        }
    }


    public struct FaceTrackingData : ITrackingData
    {
        public float MouthOpen { get; init; }
        public float BrowDownLeft { get; init; }
        public float BrowDownRight { get; init; }
        public float BrowInnerUp { get; init; }
        public float BrowOuterUpLeft { get; init; }
        public float BrowOuterUpRight { get; init; }
        public float EyeSquintLeft { get; init; }
        public float EyeSquintRight { get; init; }
        public float EyeWideLeft { get; init; }
        public float EyeWideRight { get; init; }
        public float JawForward { get; init; }
        public float JawLeft { get; init; }
        public float JawRight { get; init; }
        public float MouthFrownLeft { get; init; }
        public float MouthFrownRight { get; init; }
        public float MouthPucker { get; init; }
        public float MouthShrugLower { get; init; }
        public float MouthShrugUpper { get; init; }
        public float NoseSneerLeft { get; init; }
        public float NoseSneerRight { get; init; }
        public float MouthLowerDownLeft { get; init; }
        public float MouthLowerDownRight { get; init; }
        public float MouthLeft { get; init; }
        public float MouthRight { get; init; }
        public float EyeLookDownLeft { get; init; }
        public float EyeLookDownRight { get; init; }
        public float EyeLookUpLeft { get; init; }
        public float EyeLookUpRight { get; init; }
        public float EyeLookInLeft { get; init; }
        public float EyeLookInRight { get; init; }
        public float EyeLookOutLeft { get; init; }
        public float EyeLookOutRight { get; init; }
        public float CheekPuff { get; init; }
        public float CheekSquintLeft { get; init; }
        public float CheekSquintRight { get; init; }
        public float JawOpen { get; init; }
        public float MouthClose { get; init; }
        public float MouthFunnel { get; init; }
        public float MouthDimpleLeft { get; init; }
        public float MouthDimpleRight { get; init; }
        public float MouthStretchLeft { get; init; }
        public float MouthStretchRight { get; init; }
        public float MouthRollLower { get; init; }
        public float MouthRollUpper { get; init; }
        public float MouthPressLeft { get; init; }
        public float MouthPressRight { get; init; }
        public float MouthUpperUpLeft { get; init; }
        public float MouthUpperUpRight { get; init; }
        public float MouthSmileLeft { get; init; }
        public float MouthSmileRight { get; init; }
        public float TongueOut { get; init; }
        public float EyeBlinkLeft { get; init; }
        public float EyeBlinkRight { get; init; }


        public void ToString(StringBuilder sb)
        {
            //Spaces correspond to spaces in GetTrackingDataHeader, don't change it
            sb.Append(EyeSquintLeft); sb.Append(";");
            sb.Append(EyeSquintRight); sb.Append(";");
            sb.Append(EyeWideLeft); sb.Append(";");
            sb.Append(EyeWideRight); sb.Append(";");
            sb.Append(EyeBlinkLeft); sb.Append(";");
            sb.Append(EyeBlinkRight); sb.Append(";");
            sb.Append(EyeLookDownLeft); sb.Append(";");
            sb.Append(EyeLookDownRight); sb.Append(";");

            sb.Append(EyeLookUpLeft); sb.Append(";");
            sb.Append(EyeLookUpRight); sb.Append(";");
            sb.Append(EyeLookInLeft); sb.Append(";");
            sb.Append(EyeLookInRight); sb.Append(";");
            sb.Append(EyeLookOutLeft); sb.Append(";");
            sb.Append(EyeLookOutRight); sb.Append(";");


            sb.Append(BrowDownLeft); sb.Append(";");
            sb.Append(BrowDownRight); sb.Append(";");
            sb.Append(BrowInnerUp); sb.Append(";");
            sb.Append(BrowOuterUpLeft); sb.Append(";");
            sb.Append(BrowOuterUpRight); sb.Append(";");


            sb.Append(JawOpen); sb.Append(";");
            sb.Append(JawForward); sb.Append(";");
            sb.Append(JawLeft); sb.Append(";");
            sb.Append(JawRight); sb.Append(";");


            sb.Append(CheekPuff); sb.Append(";");
            sb.Append(CheekSquintLeft); sb.Append(";");
            sb.Append(CheekSquintRight); sb.Append(";");


            sb.Append(NoseSneerLeft); sb.Append(";");
            sb.Append(NoseSneerRight); sb.Append(";");


            sb.Append(MouthOpen); sb.Append(";");
            sb.Append(MouthClose); sb.Append(";");
            sb.Append(MouthLeft); sb.Append(";");
            sb.Append(MouthRight); sb.Append(";");
            sb.Append(MouthSmileLeft); sb.Append(";");
            sb.Append(MouthSmileRight); sb.Append(";");
            sb.Append(MouthFrownLeft); sb.Append(";");
            sb.Append(MouthFrownRight); sb.Append(";");
            sb.Append(MouthPressLeft); sb.Append(";");
            sb.Append(MouthPressRight); sb.Append(";");

            sb.Append(MouthDimpleLeft); sb.Append(";");
            sb.Append(MouthDimpleRight); sb.Append(";");
            sb.Append(MouthStretchLeft); sb.Append(";");
            sb.Append(MouthStretchRight); sb.Append(";");
            sb.Append(MouthLowerDownLeft); sb.Append(";");
            sb.Append(MouthLowerDownRight); sb.Append(";");
            sb.Append(MouthUpperUpLeft); sb.Append(";");
            sb.Append(MouthUpperUpRight); sb.Append(";");

            sb.Append(MouthShrugLower); sb.Append(";");
            sb.Append(MouthShrugUpper); sb.Append(";");
            sb.Append(MouthRollLower); sb.Append(";");
            sb.Append(MouthRollUpper); sb.Append(";");
            sb.Append(MouthFunnel); sb.Append(";");
            sb.Append(MouthPucker); sb.Append(";");


            sb.Append(TongueOut); sb.Append(";");
        }


        public static string GetTrackingDataHeader()
        {
            //Spaces correspond to spaces in ToString(), don't change it
            string header = string.Empty;
            header += ("Facial_LeftEye_Squint;Facial_RightEye_Squint;Facial_LeftEye_Wide;Facial_RightEye_Wide;Facial_LeftEye_Blink;Facial_RightEye_Blink;Facial_LeftEye_LookDown;Facial_RightEye_LookDown;");

            header += ("Facial_LeftEye_LookUp;Facial_RightEye_LookUp;Facial_LeftEye_LookIn;Facial_RightEye_LookIn;Facial_LeftEye_LookOut;Facial_RightEye_LookOut;");


            header += ("Facial_BrowDownLeft;Facial_BrowDownRight;Facial_BrowInnerUp;Facial_BrowOuterUpLeft;Facial_BrowOuterUpRight;");


            header += ("Facial_JawOpen;Facial_JawForward;Facial_JawLeft;Facial_JawRight;");


            header += ("Facial_CheekPuff;Facial_CheekSquintLeft;Facial_CheekSquintRight;");


            header += ("Facial_NoseSneerLeft;Facial_NoseSneerRight;");


            header += ("Facial_MouthOpen;Facial_MouthClose;Facial_MouthLeft;Facial_MouthRight;Facial_MouthSmileLeft;Facial_MouthSmileRight;Facial_MouthFrownLeft;Facial_MouthFrownRight;Facial_MouthPressLeft;Facial_MouthPressRight;");

            header += ("Facial_MouthDimpleLeft;Facial_MouthDimpleRight;Facial_MouthStretchLeft;Facial_MouthStretchRight;Facial_MouthLowerDownLeft;Facial_MouthLowerDownRight;Facial_MouthUpperUpLeft;Facial_MouthUpperUpRight;");

            header += ("Facial_MouthShrugLower;Facial_MouthShrugUpper;Facial_MouthRollLower;Facial_MouthRollUpper;Facial_MouthFunnel;Facial_MouthPucker;");


            header += ("Facial_TongueOut;");

            return header;
        }


        /*
        public void ToStringReflection(StringBuilder sb)
        {
            foreach (System.Reflection.PropertyInfo prop in this.GetType().GetProperties())
            {
                sb.Append(prop.GetValue(this));
                sb.Append(";");
            }
        }

     
        public static string GetTrackingDataHeaderReflection()
        {
            string header = new string("");
            foreach (PropertyInfo trackingDataProperty in typeof(FaceTrackingData).GetProperties())
            {
                header += (trackingDataProperty.Name);
                header += (";");
            }
            return header;
        }
        */
    }
}