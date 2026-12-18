using UnityEngine;

namespace Sasha19.MainShared.Configs
{
    /// <summary>
    /// Tune values for orbit rotation, zoom and wall collision.
    /// </summary>
    public interface ICameraPropertySettings
    {
        /// <summary>Degrees added per pixel of mouse movement.</summary>
        float MouseSensitivity { get; }

        /// <summary>Slerp speed of the camera rotation toward the look angles.</summary>
        float RotationLerpSpeed { get; }

        /// <summary>Lowest pitch, in degrees. Negative looks up.</summary>
        float MinPitchAngle { get; }

        /// <summary>Highest pitch, in degrees. Positive looks down.</summary>
        float MaxPitchAngle { get; }

        /// <summary>World units added or removed per scroll notch.</summary>
        float ZoomSpeed { get; }

        /// <summary>Closest orbit distance the scroll wheel can select.</summary>
        float MinDistance { get; }

        /// <summary>Farthest orbit distance the scroll wheel can select.</summary>
        float MaxDistance { get; }

        /// <summary>Distance used before the first scroll.</summary>
        float InitialZoom { get; }

        /// <summary>Lerp speed used while the applied zoom catches the desired distance and while follow eases.</summary>
        float TransitionSpeed { get; }

        /// <summary>Layers treated as walls. The player layer stays out of this mask.</summary>
        LayerMask CollisionLayers { get; }

        /// <summary>Gap kept between the camera and a hit wall.</summary>
        float CollisionPadding { get; }

        /// <summary>Seconds used when the camera eases back out after a wall.</summary>
        float ZoomSmoothTime { get; }
    }
}
