using Sasha19.Infrastructures.InputGame;
using Sasha19.MainShared.Configs;



namespace Sasha19.MainCamera
{
    /// <summary>
    /// Entry point of the orbit camera: settings, input, look command and drive.
    /// </summary>
    public interface ICameraComponentFacade
    {
        /// <summary>Tune values for rotation, zoom and wall distance.</summary>
        ICameraPropertySettings CameraSettings { get; }

        /// <summary>Look and scroll values for the current frame.</summary>
        ICameraPlayerInput CameraInput { get; }

        /// <summary>Writes mouse look and scroll into orbit state.</summary>
        ICameraMouseInputCommand MouseInputCommand { get; }

        /// <summary>Applies follow, rotation and zoom to the camera transform.</summary>
        ICameraPlayreDrive CameraDrive { get; }

        ICameraCollisionCommand CameraCollision {  get; }
    }
}
