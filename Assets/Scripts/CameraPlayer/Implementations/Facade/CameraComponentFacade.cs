using Sasha19.Infrastructures.InputGame;
using Sasha19.MainShared.Configs;
using Sasha19.MyCamera;
using UnityEngine;
using Zenject;


namespace Sasha19.MainCamera
{
    /// <summary>
    /// Ticks the orbit camera: reads input, updates look state, then follow, rotate and zoom.
    /// </summary>
    public sealed class CameraComponentFacade : MonoBehaviour, ICameraComponentFacade
    {
        [SerializeField] private Transform _lookTarget;
        [SerializeField] private CinemaCameraCollision _cameraCollision;
         
        [Inject]
        public void Construct(
            ICameraPropertySettings cameraSettings, 
            ICameraMouseInputCommand mouseCommand, 
            ICameraPlayerInput cameraInput,
            ICameraPlayreDrive cameraDrive)
        {
            CameraSettings = cameraSettings; 
            MouseInputCommand = mouseCommand;
            CameraInput = cameraInput; 
            CameraDrive = cameraDrive;

            if(CameraDrive is not CameraPlayreDrive drive)
                throw new MissingReferenceException("CameraPlayreDrive is not assigned.");

            drive.BindCameraDriveTarget(_lookTarget, transform);
        }
         
        public ICameraPropertySettings CameraSettings { get; private set; } 
        public ICameraMouseInputCommand MouseInputCommand { get; private set; } 
        public ICameraPlayerInput CameraInput { get; private set; }
        public ICameraPlayreDrive CameraDrive { get; private set; }


        private void Start()
        {
            if (_cameraCollision == null)
                _cameraCollision = GetComponent<CinemaCameraCollision>();

            if (_cameraCollision == null)
                throw new MissingReferenceException("CinemaCameraCollision is not assigned.");

            if (_lookTarget == null)
                throw new MissingReferenceException("Camera look target is not assigned.");

            Cursor.lockState = CursorLockMode.Locked;
        }

        private void LateUpdate()
        {
            var scroll = CameraInput.GetScroll();
            var delta = CameraInput.GetDelta();

            MouseInputCommand.MouseScroll(scroll);
            MouseInputCommand.MouseDelta(delta);

            if (_lookTarget == null)
                return;
            CameraDrive.FollowCamera();
            CameraDrive.RotateCamera();
            CameraDrive.ZoomCamera();
        }
         
    }
}
