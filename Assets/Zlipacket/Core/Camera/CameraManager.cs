using Unity.Cinemachine;
using UnityEngine;
using Zlipacket.Core.Tools.Utilities;

namespace Zlipacket.Core.Camera
{
    using Camera = UnityEngine.Camera;
    
    public class CameraManager : Singleton<CameraManager>
    {
        public new Camera camera;
        public CinemachineCamera cinemachineCamera;
    }
}
