namespace Sasha19.MainCamera
{
    /// <summary>
    /// Read-only result of the latest wall test.
    /// </summary>
    public interface ICameraCollisionState
    {
        /// <summary>True when a wall is closer than the requested distance.</summary>
        bool IsHit { get; }

        /// <summary>Distance the camera is allowed to keep after the wall test.</summary>
        float TargetScroll { get; }

        /// <summary>Same resolved distance as <see cref="TargetScroll"/> from the latest test.</summary>
        float CurrentScroll { get; }
    }
}
