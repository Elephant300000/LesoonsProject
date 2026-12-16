using Sasha19.MainShared.Configs;
using UnityEngine;
using Zenject;


namespace Sasha19.MainCamera
{
    /// <summary>
    /// Writes follow, rotation and zoom onto the camera transform bound from the facade.
    /// </summary>
    internal class CameraPlayreDrive : ICameraPlayreDrive 
    {
        public CameraPlayreDrive(
            ICameraMouseInputState mouseInputState,
            ICameraPropertySettings cameraSettings,
            ICameraCollisionCommand collisionCommand,
            ICameraCollisionState collisionState)
        {
            _mouseInputState = mouseInputState;
            _cameraSettings = cameraSettings;
            _collisionCommand = collisionCommand;
            _collisionState = collisionState;
        }
     

        private ICameraMouseInputState _mouseInputState;
        private ICameraPropertySettings _cameraSettings;
        private readonly ICameraCollisionCommand _collisionCommand;
        private readonly ICameraCollisionState _collisionState; 

        private Transform _loockTargetTr;
        private Transform _cameraTr;

        private Vector3 _offset;

       
        public void BindCameraDriveTarget(Transform loockTargetTr,Transform cameraTr)
        {
            _loockTargetTr = loockTargetTr;
            _cameraTr = cameraTr;

            if (_cameraTr == null || _loockTargetTr == null) return;
            _offset = _cameraTr.position - _loockTargetTr.position;
        }


        void ICameraPlayreDrive.FollowCamera()
        {
            if(_cameraTr == null || _loockTargetTr == null) return;
            Vector3 newPosition = _cameraTr.localRotation * _offset + _loockTargetTr.position;
            _cameraTr.position = Vector3.Lerp(_cameraTr.position, newPosition, Time.deltaTime * _cameraSettings.TransitionSpeed);
        }

        void ICameraPlayreDrive.RotateCamera()
        {
            if (_cameraTr == null || _loockTargetTr == null) return;
            Quaternion newRot = Quaternion.Euler(_mouseInputState.CurrentDelta.x, _mouseInputState.CurrentDelta.y, 0f);
            _cameraTr.rotation = Quaternion.Slerp(_cameraTr.rotation, newRot, Time.smoothDeltaTime * _cameraSettings.RotationLerpSpeed);
        }

        void ICameraPlayreDrive.ZoomCamera()
        {
            if (_cameraTr == null || _loockTargetTr == null) return;
            var distance = _mouseInputState.CurrentScroll;
            _collisionCommand.ResolveCollision(_loockTargetTr.position, distance);
            if (_collisionState.IsHit)
                distance = _collisionState.TargetScroll;

            _cameraTr.position = _loockTargetTr.position - _cameraTr.forward * distance;
        }
          
      
    }
}
