namespace Sasha19.MainCamera
{
    /// <summary>
    /// Applies follow, rotation and zoom to the bound camera transform.
    /// </summary>
    public interface ICameraPlayreDrive
    {
        /// <summary>Moves the camera with the look target, keeping the offset taken when the drive was bound.</summary>
        void FollowCamera();

        /// <summary>Slerps camera rotation to the pitch and yaw stored in the mouse state.</summary>
        void RotateCamera();

        /// <summary>Places the camera at the current scroll distance and pulls it in when a wall is hit.</summary>
        void ZoomCamera();
    }
}
