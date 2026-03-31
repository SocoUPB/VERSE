using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;


namespace VERSE 
{ 
    public class EyeTracking : MonoBehaviour
    {
       
        [field: SerializeField]
        private NetworkAvatar NetworkAvatar { get; set; }

        private Transform CenterEye { get => NetworkAvatar.CenterEyeForFollowView; }

        private Transform LeftEye { get => NetworkAvatar.AvatarData.LeftEye; }

        private Transform RightEye { get => NetworkAvatar.AvatarData.RightEye; }


        //Visualization
        [field: SerializeField]
        private GameObject LineRendererPrefabEyeTracking { get; set; }

        [field: SerializeField]
        private GameObject LineRendererPrefabGazeTracking { get; set; }

        private LineRenderer LeftEyeLineRenderer { get; set; }

        private LineRenderer RightEyeLineRenderer { get; set; }

        private LineRenderer CenterEyeLineRenderer { get; set; }

        // [field: SerializeField]
        //private GameObject SpawnOnTargetHitPrefab { get; set; }


        //Raycasts, Cache and StringBuilder
        private LayerMask LayerMask { get; set; }

        private RaycastHit[] RaycastBuffer = new RaycastHit[50]; // 50 raycasts targets, if buffer is too small random targets are lost, writing warning into debug log if we reach 50% of capacity

        private RayCastHitComparer HitComparer = new RayCastHitComparer();

        private static Dictionary<GameObject, EyeTrackingTarget> HitRayCastTargetsCache { get; set; } = new Dictionary<GameObject, EyeTrackingTarget>(53); // 53 is a good size to start.

        private StringBuilder sb = new StringBuilder(256);


        private void Start()
        {
            LayerMask = LayerMask.GetMask("EyeTrackingTargets");
        }


        //Returning the distance of the first object hit not needed yet but still left in here for now
        private (string, float) ShootRaycast(Transform eye)
        {
            Ray ray = new Ray(eye.position, eye.transform.forward);
            int numHits = Physics.RaycastNonAlloc(ray, RaycastBuffer, Mathf.Infinity, LayerMask);

            switch (numHits)
            {
                case 0:
                    return ("None", 0);
                case 1:
                    Vector3 hitRotation = GetHitRotation(ray, RaycastBuffer[0]);
                    sb.Clear();
                    sb.Append($"Name: {GetNameFromHitObject(RaycastBuffer[0].transform.gameObject)} Distance: {RaycastBuffer[0].distance:F3} ");
                    sb.Append($"HitPositionX: {RaycastBuffer[0].point.x:F3} HitPositionY: {RaycastBuffer[0].point.y:F3} HitPositionZ: {RaycastBuffer[0].point.z:F3} ");
                    sb.Append($"HitRotationX: {hitRotation.x:F3} HitRotationY: {hitRotation.y:F3} HitRotationZ: {hitRotation.z:F3}");

                    return (sb.ToString(), RaycastBuffer[0].distance);
                case >=2:
                    sb.Clear();
                    //Newer unity version use span to sort, so we do not allocate on heap...
                    Array.Sort<RaycastHit>(RaycastBuffer, 0, numHits, HitComparer);
                    
                    for (int i = 0; i < numHits; ++i) 
                    {
                        Vector3 hitRotationLoop = GetHitRotation(ray, RaycastBuffer[i]);
                        sb.Clear();
                        sb.Append($"Name: {GetNameFromHitObject(RaycastBuffer[i].transform.gameObject)} Distance: {RaycastBuffer[i].distance:F3} ");
                        sb.Append($"HitPositionX: {RaycastBuffer[i].point.x:F3} HitPositionY: {RaycastBuffer[i].point.y:F3} HitPositionZ: {RaycastBuffer[i].point.z:F3} ");
                        sb.Append($"HitRotationX: {hitRotationLoop.x:F3} HitRotationY: {hitRotationLoop.y:F3} HitRotationZ: {hitRotationLoop.z:F3}");

                        sb.Append("  ");
                        if (i < numHits - 1) sb.Append(" -> ");
                    }
                    
                    return (sb.ToString(), RaycastBuffer[0].distance);
                default:
                    return ("This should never happen", 0);
            }
        }


        private Vector3 GetHitRotation(Ray ray, RaycastHit hit) 
        {
            Quaternion rayRot = Quaternion.LookRotation(-ray.direction);
            Quaternion surfRot = Quaternion.LookRotation(hit.normal);

            Quaternion relativeRot = Quaternion.Inverse(surfRot) * rayRot;

            return relativeRot.eulerAngles;
        }


        private class RayCastHitComparer : IComparer<UnityEngine.RaycastHit>
        {
            public int Compare(UnityEngine.RaycastHit x, UnityEngine.RaycastHit y) 
            {
                return -(y.distance.CompareTo(x.distance));
            }
        }


        private string GetNameFromHitObject(GameObject targetGameObject) 
        {
            if (GetTrackingTargetFromCache(targetGameObject, out EyeTrackingTarget target)) 
            { 
                //Handle IEyeTrackingTarget e.g. call methods on it here. like adding time to a counter
                return target.TrackingName;
            }
            return targetGameObject.name + "ADD AN EyeTrackingTarget SCRIPT TO GameObject!";
        }


        private bool GetTrackingTargetFromCache(GameObject targetGameObject, out EyeTrackingTarget target) 
        {
            //If target was in cache just return
            if (HitRayCastTargetsCache.TryGetValue(targetGameObject, out target))
            {
                return true;
            }
            //Else add target to cache
            else
            {
                if (targetGameObject.TryGetComponent<EyeTrackingTarget>(out target))
                {
                    Debug.Log($"Target {target.TrackingName} has been added to cache");
                    HitRayCastTargetsCache[targetGameObject] = target;
                    return true;
                }
            }
            return false;
        }


        public void VisualizeEyeTracking(bool visualizeEyeTracking, bool visualizeGazeTracking) 
        {
            if (LeftEyeLineRenderer == null || RightEyeLineRenderer == null || CenterEyeLineRenderer == null)
            {
                CenterEyeLineRenderer = GameObject.Instantiate(LineRendererPrefabGazeTracking, CenterEye.transform).GetComponent<LineRenderer>();
                LeftEyeLineRenderer = GameObject.Instantiate(LineRendererPrefabEyeTracking, LeftEye.transform).GetComponent<LineRenderer>();
                RightEyeLineRenderer = GameObject.Instantiate(LineRendererPrefabEyeTracking, RightEye.transform).GetComponent<LineRenderer>();
            }
            CenterEyeLineRenderer.enabled = visualizeGazeTracking;
            LeftEyeLineRenderer.enabled = visualizeEyeTracking;
            RightEyeLineRenderer.enabled = visualizeEyeTracking;       
        }


        public void GetEyeTrackingData(TrackingData data)
        {
            (string centerEyeTargets, float distanceCenterEyeToFirstTrackingTarget) = ShootRaycast(CenterEye);
            (string leftEyeTargets, float distanceLeftEyeToFirstTrackingTarget) = ShootRaycast(LeftEye);
            (string rightEyeTargets, float distanceRightEyeToFirstTrackingTarget) = ShootRaycast(RightEye);
            

            data.EyeTrackingData = new EyeTrackingData()
            {
                //Left Eye
                LeftEyePositionX = LeftEye.position.x,
                LeftEyePositionY = LeftEye.position.y,
                LeftEyePositionZ = LeftEye.position.z,

                LeftEyeRotationX = LeftEye.rotation.eulerAngles.x,
                LeftEyeRotationY = LeftEye.rotation.eulerAngles.y,
                LeftEyeRotationZ = LeftEye.rotation.eulerAngles.z,

                LeftEyeForwardX = LeftEye.forward.x,
                LeftEyeForwardY = LeftEye.forward.y,
                LeftEyeForwardZ = LeftEye.forward.z,

                LeftEyeTarget = leftEyeTargets, //Raycast

                //Right Eye
                RightEyePositionX = RightEye.position.x,
                RightEyePositionY = RightEye.position.y,
                RightEyePositionZ = RightEye.position.z,

                RightEyeRotationX = RightEye.rotation.eulerAngles.x,
                RightEyeRotationY = RightEye.rotation.eulerAngles.y,
                RightEyeRotationZ = RightEye.rotation.eulerAngles.z,

                RightEyeForwardX = RightEye.forward.x,
                RightEyeForwardY = RightEye.forward.y,
                RightEyeForwardZ = RightEye.forward.z,

                RightEyeTarget = rightEyeTargets, //Raycast

                //Gaze
                GazePositionX = CenterEye.position.x,
                GazePositionY = CenterEye.position.y,
                GazePositionZ = CenterEye.position.z,

                GazeRotationX = CenterEye.rotation.eulerAngles.x,
                GazeRotationY = CenterEye.rotation.eulerAngles.y,
                GazeRotationZ = CenterEye.rotation.eulerAngles.z,

                OffsetGazeLeftEyeRotationX = CenterEye.rotation.eulerAngles.x - LeftEye.rotation.eulerAngles.x,
                OffsetGazeLeftEyeRotationY = CenterEye.rotation.eulerAngles.y - LeftEye.rotation.eulerAngles.y,
                OffsetGazeLeftEyeRotationZ = CenterEye.rotation.eulerAngles.z - LeftEye.rotation.eulerAngles.z,

                OffsetGazeRightEyeRotationX = CenterEye.rotation.eulerAngles.x - RightEye.rotation.eulerAngles.x,
                OffsetGazeRightEyeRotationY = CenterEye.rotation.eulerAngles.y - RightEye.rotation.eulerAngles.y,
                OffsetGazeRightEyeRotationZ = CenterEye.rotation.eulerAngles.z - RightEye.rotation.eulerAngles.z,

                CenterEyeTarget = centerEyeTargets, //Raycast
            };
        }
    }



    public struct EyeTrackingData : ITrackingData
    {
        //Left Eye
        public float LeftEyePositionX { get; init; }
        public float LeftEyePositionY { get; init; }
        public float LeftEyePositionZ { get; init; }

        public float LeftEyeRotationX { get; init; }
        public float LeftEyeRotationY { get; init; }
        public float LeftEyeRotationZ { get; init; }

        public float LeftEyeForwardX { get; init; }
        public float LeftEyeForwardY { get; init; }
        public float LeftEyeForwardZ { get; init; }


        //Left Eye Raycast
        public string LeftEyeTarget { get; init; }


        //Right Eye
        public float RightEyePositionX { get; init; }
        public float RightEyePositionY { get; init; }
        public float RightEyePositionZ { get; init; }

        public float RightEyeRotationX { get; init; }
        public float RightEyeRotationY { get; init; }
        public float RightEyeRotationZ { get; init; }

        public float RightEyeForwardX { get; init; }
        public float RightEyeForwardY { get; init; }
        public float RightEyeForwardZ { get; init; }


        //Right Eye Raycast
        public string RightEyeTarget { get; init; }


        //Gaze
        public float GazePositionX { get; init; }
        public float GazePositionY { get; init; }
        public float GazePositionZ { get; init; }

        public float GazeRotationX { get; init; }
        public float GazeRotationY { get; init; }
        public float GazeRotationZ { get; init; }

        //Offsets rotation gaze to eyes
        public float OffsetGazeLeftEyeRotationX { get; init; }
        public float OffsetGazeLeftEyeRotationY { get; init; }
        public float OffsetGazeLeftEyeRotationZ { get; init; }

        public float OffsetGazeRightEyeRotationX { get; init; }
        public float OffsetGazeRightEyeRotationY { get; init; }
        public float OffsetGazeRightEyeRotationZ { get; init; }

        //CenterEye Raycast
        public string CenterEyeTarget { get; init; }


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
            string header = string.Empty;
            header += ("LeftEye_Pos_X;LeftEye_Pos_Y;LeftEye_Pos_Z;LeftEye_Rot_X;LeftEye_Rot_Y;LeftEye_Rot_Z;LeftEye_Forward_X;LeftEye_Forward_Y;LeftEye_Forward_Z;LeftEye_Targets;");
            header += ("RightEye_Pos_X;RightEye_Pos_Y;RightEye_Pos_Z;RightEye_Rot_X;RightEye_Rot_Y;RightEye_Rot_Z;RightEye_Forward_X;RightEye_Forward_Y;RightEye_Forward_Z;RightEye_Targets;");
            header += ("Gaze_Pos_X;Gaze_Pos_Y;Gaze_Pos_Z;Gaze_Rot_X;Gaze_Rot_Y;Gaze_Rot_Z;GazeOffset_LeftEye_Rot_X;GazeOffset_LeftEye_Rot_Y;GazeOffset_LeftEye_Rot_Z;" +
                       "GazeOffset_RightEye_Rot_X;GazeOffset_RightEye_Rot_Y;GazeOffset_RightEye_Rot_Z;Gaze_Targets;");
            return header;
        }
    }
}