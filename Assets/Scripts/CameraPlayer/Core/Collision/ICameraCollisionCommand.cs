using UnityEngine;

namespace Sasha19.MainCamera
{
    /// <summary>
    /// Shortens the orbit distance when a wall lies between the look target and the camera.
    /// </summary>
    public interface ICameraCollisionCommand
    {
        /// <summary>
        /// Casts from the look point along the camera back and stores the allowed distance.
        /// </summary>
        /// <param name="lookOrigin">World point the camera looks at.</param>
        /// <param name="desiredDistance">Distance requested before the wall test.</param>
        void ResolveCollision(Vector3 lookOrigin, float desiredDistance);
    }
}
