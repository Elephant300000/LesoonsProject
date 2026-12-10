using UnityEngine;


namespace Sasha19.MainCamera
{
    /// <summary>
    /// Writes look and zoom input into <see cref="ICameraMouseInputState"/>.
    /// </summary>
    public interface ICameraMouseInputCommand
    {
        /// <summary>Adds mouse delta to yaw and pitch. Pitch is clamped by settings.</summary>
        /// <param name="delta">Mouse delta in pixels. X is yaw, Y is pitch.</param>
        void MouseDelta(Vector2 delta);

        /// <summary>Moves the desired distance by the scroll notch and eases the applied distance toward it.</summary>
        /// <param name="zoom">Scroll delta. Y is the notch, positive zooms in.</param>
        void MouseScroll(Vector2 zoom);
    }
}
