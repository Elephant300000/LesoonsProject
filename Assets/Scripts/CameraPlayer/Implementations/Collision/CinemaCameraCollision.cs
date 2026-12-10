using Sasha19.MainCamera;
using Sasha19.MainShared.Configs;
using System;
using UnityEngine;
using Zenject;

namespace Sasha19.MyCamera
{
    /// <summary>
    /// Raycasts from the look pivot along the camera back and stores the shortened orbit distance.
    /// </summary>
    public sealed class CinemaCameraCollision : MonoBehaviour, ICameraCollisionCommand, ICameraCollisionState
    {
        private const float MinResolvedDistance = 0.1f;

        public bool IsHit { get; private set; }

        public float TargetScroll { get; private set; }

        public float CurrentScroll { get; private set; }

        private ICameraPropertySettings _cameraSettings;

        [Inject]
        public void Construct(ICameraPropertySettings cameraSettings)
        {
            _cameraSettings = cameraSettings ?? throw new ArgumentNullException(nameof(cameraSettings));

            var initialZoom = Mathf.Clamp(
                _cameraSettings.InitialZoom,
                _cameraSettings.MinDistance,
                _cameraSettings.MaxDistance);
            TargetScroll = initialZoom;
            CurrentScroll = initialZoom;
        }

        void ICameraCollisionCommand.ResolveCollision(Vector3 lookOrigin, float desiredDistance)
        {
            if (_cameraSettings == null)
                throw new InvalidOperationException("Camera collision settings are not injected.");

            desiredDistance = Mathf.Clamp(desiredDistance, _cameraSettings.MinDistance, _cameraSettings.MaxDistance);

            var rayDirection = transform.rotation * Vector3.back;
            if (rayDirection.sqrMagnitude < 0.0001f)
            {
                SetResolved(desiredDistance, false);
                return;
            }

            rayDirection.Normalize();
            var castDistance = desiredDistance + _cameraSettings.CollisionPadding;
            if (!TryShorten(lookOrigin, rayDirection, castDistance, desiredDistance, out var resolved))
            {
                SetResolved(desiredDistance, false);
                return;
            }

            SetResolved(resolved, true);
        }

        private bool TryShorten(
            Vector3 lookOrigin,
            Vector3 rayDirection,
            float castDistance,
            float desiredDistance,
            out float resolved)
        {
            resolved = desiredDistance;
            if (!Physics.Raycast(
                    lookOrigin,
                    rayDirection,
                    out var hit,
                    castDistance,
                    _cameraSettings.CollisionLayers,
                    QueryTriggerInteraction.Ignore))
                return false;

            resolved = Mathf.Max(MinResolvedDistance, hit.distance - _cameraSettings.CollisionPadding);
            resolved = Mathf.Min(resolved, desiredDistance);
            return true;
        }

        private void SetResolved(float distance, bool isHit)
        {
            TargetScroll = distance;
            CurrentScroll = distance;
            IsHit = isHit;
        }
    }
}
