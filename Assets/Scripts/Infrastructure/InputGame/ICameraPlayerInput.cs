using UnityEngine;

namespace Sasha19.Infrastructures.InputGame
{
    /// <summary>
    /// Raw look and scroll input for the orbit camera.
    /// </summary>
    public interface ICameraPlayerInput
    {
        /// <summary>Mouse delta for this frame. X is yaw, Y is pitch.</summary>
        Vector2 GetDelta();

        /// <summary>Scroll delta for this frame. Y is the zoom notch.</summary>
        Vector2 GetScroll();
    }
}
