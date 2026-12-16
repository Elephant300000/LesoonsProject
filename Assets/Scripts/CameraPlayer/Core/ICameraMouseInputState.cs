using UnityEngine;


namespace Sasha19.MainCamera
{
    /// <summary>
    /// Read-only look angles and zoom distances written by <see cref="ICameraMouseInputCommand"/>.
    /// </summary>
    public interface ICameraMouseInputState
    {
        /// <summary>Distance eased toward <see cref="TargetScroll"/>.</summary>
        float CurrentScroll { get; }

        /// <summary>Distance selected by the scroll wheel, before the wall test.</summary>
        float TargetScroll { get; }

        /// <summary>Orbit euler angles. X is pitch, Y is yaw.</summary>
        Vector3 CurrentDelta { get; }
    }
}
