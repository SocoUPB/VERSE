using UnityEngine;

namespace VERSE 
{
    [System.Flags]
    public enum AvatarControllerType
    {
        Sitting = 1 << 0,
        Walking = 1 << 1,
        SomethingElseForTesting = 1 << 2,
    }

    public abstract class AvatarController : MonoBehaviour
    {
        public abstract VERSE.AvatarData AvatarData { get; protected set; }
        public abstract GameObject CenterEye { get; protected set; }
        public abstract void RecenterAvatar();
        public abstract void SetFemale();
        public abstract void SetMale();
    }
}

