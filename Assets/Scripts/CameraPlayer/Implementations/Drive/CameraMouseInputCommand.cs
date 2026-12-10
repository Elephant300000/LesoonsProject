using Sasha19.MainShared.Configs;
using System;
using UnityEngine;


namespace Sasha19.MainCamera
{
    /// <summary>
    /// Accumulates mouse look and scroll into orbit state. Does not move the transform and does not raycast.
    /// </summary>
    internal sealed class CameraMouseInputCommand : ICameraMouseInputCommand, ICameraMouseInputState
    {
        public CameraMouseInputCommand( 
            ICameraPropertySettings cameraSettings)
        { 
            _cameraSettings = cameraSettings ?? throw new ArgumentNullException(nameof(cameraSettings));

            var initialZoom = Mathf.Clamp(
               _cameraSettings.InitialZoom,
               _cameraSettings.MinDistance,
               _cameraSettings.MaxDistance);

            CurrentScroll = initialZoom;
            TargetScroll = initialZoom;
        }
         
        private readonly ICameraPropertySettings _cameraSettings;
         
        private float _mouseX;
        private float _mouseY; 
        public float CurrentScroll { get; private set; }
        public float TargetScroll { get; private set; }
        public Vector3 CurrentDelta { get; private set; }

       

        void ICameraMouseInputCommand.MouseDelta(Vector2 delta)
        {
            _mouseX += delta.x * _cameraSettings.MouseSensitivity;
            _mouseY -= delta.y * _cameraSettings.MouseSensitivity;
            _mouseY = Mathf.Clamp(_mouseY, _cameraSettings.MinPitchAngle, _cameraSettings.MaxPitchAngle);
            CurrentDelta = new Vector3(_mouseY, _mouseX, 0f);
        }

        void ICameraMouseInputCommand.MouseScroll(Vector2 zoom)
        {
            if (Mathf.Abs(zoom.y) > 0.01f)
            {
                var notches = zoom.y;
                if (Mathf.Abs(notches) > 20f)
                    notches /= 120f;

                TargetScroll = Mathf.Clamp(
                    TargetScroll - notches * _cameraSettings.ZoomSpeed,
                    _cameraSettings.MinDistance,
                    _cameraSettings.MaxDistance);
            }

            CurrentScroll = Mathf.Lerp(CurrentScroll, TargetScroll, Time.deltaTime * _cameraSettings.TransitionSpeed);
            CurrentScroll = Mathf.Clamp(CurrentScroll, _cameraSettings.MinDistance, _cameraSettings.MaxDistance);
        }
       
    }
}
