using ReadyPlayerMe.Core;
using UnityEngine;

namespace VERSE
{
    public class WalkingAvatarController : AvatarController
    {
        [field: SerializeField]
        public GameObject OVRCameraRig { get; private set; }

        [field: SerializeField]
        public override GameObject CenterEye { get; protected set; }

        [field: SerializeField]
        private GameObject MaleAvatarRetargeter { get; set; }

        [field: SerializeField]
        private GameObject FemaleAvatarRetargeter { get; set; }

        [field: SerializeField]
        public override AvatarData AvatarData { get; protected set; }

        [field: SerializeField]
        public AvatarData MaleAvatarData { get; set; }

        [field: SerializeField]
        private AvatarData FemaleAvatarData { get; set; }

        public OutfitGender outfitGender;

        public override void RecenterAvatar()
        {
            throw new System.NotImplementedException();
        }

        public override void SetMale()
        {
            AvatarData = MaleAvatarData;

            MaleAvatarData.gameObject.SetActive(true);
            MaleAvatarRetargeter.SetActive(true);

            outfitGender = OutfitGender.Masculine;

            FemaleAvatarData.gameObject.SetActive(false);
            FemaleAvatarRetargeter.SetActive(false);
        }


        public override void SetFemale()
        {
            AvatarData = FemaleAvatarData;

            FemaleAvatarData.gameObject.SetActive(true);
            FemaleAvatarRetargeter.SetActive(true);

            outfitGender = OutfitGender.Feminine;

            MaleAvatarData.gameObject.SetActive(false);
            MaleAvatarRetargeter.SetActive(false);
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
