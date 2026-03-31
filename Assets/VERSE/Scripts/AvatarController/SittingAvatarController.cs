using System.Collections;
using UnityEngine;


namespace VERSE
{
    public class SittingAvatarController : AvatarController
    {
        [field: SerializeField]
        public GameObject OVRCameraRig { get; private set; }

        [field: SerializeField]
        public override GameObject CenterEye { get; protected set; }

        [field: SerializeField]
        private GameObject MaleBodyTrackingRig { get; set; }

        [field: SerializeField]
        private GameObject FemaleBodyTrackingRig { get; set; }

        [field: SerializeField]
        public override AvatarData AvatarData { get; protected set; }

        [field: SerializeField]
        public AvatarData MaleAvatarData { get; set; }

        [field: SerializeField]
        private AvatarData FemaleAvatarData { get; set; }

        [field: SerializeField]
        public GameObject MaleIKTarget { get; private set; }

        [field: SerializeField]
        public GameObject FemaleIKTarget { get; private set; }

        // These are important and show the head postition (head joint) when sitting
        Vector3 HeadPositionMale = new Vector3(2.0207653506076896e-7f, 1.2242603302001954f, 0.019537068903446199f);
        Vector3 HeadPositionFemale = new Vector3(1.0804047656520766e-9f, 1.141784906387329f, 0.02536083199083805f);

        private (Vector3 position, Quaternion rotation) Spawnpoint { get; set; }

        private bool recenteredOnInit = false;

        public bool Male { get; private set; }



        private void Awake()
        {
            Spawnpoint = (transform.position, transform.rotation);
        }

        public void Start()
        {
            //SetFemale();
            //AvatarData.MeshRenderer.enabled = true;
        }
        public override void SetMale()
        {
            AvatarData = MaleAvatarData;

            MaleAvatarData.gameObject.SetActive(true);
            MaleBodyTrackingRig.SetActive(true);
            Male = true;

            FemaleAvatarData.gameObject.SetActive(false);
            FemaleBodyTrackingRig.SetActive(false);
        }


        public override void SetFemale()
        {
            AvatarData = FemaleAvatarData;

            FemaleAvatarData.gameObject.SetActive(true);
            FemaleBodyTrackingRig.SetActive(true);
            Male = false;

            MaleAvatarData.gameObject.SetActive(false);
            MaleBodyTrackingRig.SetActive(false);
        }

        
        private void Update()
        {
            
            if (!recenteredOnInit && OVRCameraRig.GetComponent<OVRManager>().isUserPresent) { RecenterAvatar(); recenteredOnInit = true; Debug.Log("Recentered"); }
            
            if (Input.GetKeyDown(KeyCode.R))
            {

                CorrectHeadPosition();

            }
            if (Input.GetKeyDown(KeyCode.T))
            {
                CorrectRotation();
            }
        }


        public override void RecenterAvatar() 
        {
            CorrectRotation();
            CorrectHeadPosition();
        }


        private void CorrectHeadPosition()
        {
            // OVRCameraRig.transform.localRotation -= CenterEyeAnchor.transform.rotation;
            var newPositon = (Male ? HeadPositionMale - MaleIKTarget.transform.position : HeadPositionFemale - FemaleIKTarget.transform.position) + transform.position;
            OVRCameraRig.transform.position += newPositon;
        }


        private void CorrectRotation() 
        {
            float currentCenterEyeRotationY;

            if (CenterEye.transform.localRotation.eulerAngles.y > 180)
            {
                currentCenterEyeRotationY = CenterEye.transform.localRotation.eulerAngles.y - 360;
            }
            else
            {
                currentCenterEyeRotationY = CenterEye.transform.localRotation.eulerAngles.y;
            }
            //Debug.Log(new Vector3(0, Spawnpoint.rotation.y - currentCenterEyeRotationY, 0));
            OVRCameraRig.transform.localRotation = Quaternion.Euler(0, Spawnpoint.rotation.y - currentCenterEyeRotationY, 0);

            ///Debug.Log(new Vector3(0, RotationParticipant1.y - currentCenterEyeRotationY, 0)); Old might not be needed anymore
            ///OVRCameraRig.transform.localRotation = Quaternion.Euler(0, RotationParticipant1.y - currentCenterEyeRotationY, 0);
        }
    }
}
