using UnityEngine;

namespace Sasha19.MainShared.Configs
{
    /// <summary>
    /// ScriptableObject source of <see cref="ICameraPropertySettings"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "cameraProperty", menuName = "GamePlaySettings/CameraProperty")]
    public sealed class CameraPropertySettings : ScriptableObject, ICameraPropertySettings
    {
        [field: Header("Delta Rotate")]
        [field: Tooltip("Градусы на один пиксель движения мыши. Ось X крутит yaw, ось Y — pitch.")]
        [field: Range(0.02f, 0.5f)]
        [field: SerializeField]
        public float MouseSensitivity { get; private set; } = 0.1f;

        [field: Tooltip("Скорость доворота камеры к углу мыши.")]
        [field: Range(1f, 10f)]
        [field: SerializeField]
        public float RotationLerpSpeed { get; private set; } = 9f;

        [field: Tooltip("Нижний предел pitch в градусах. Отрицательное значение смотрит вверх.")]
        [field: Range(-90f, 0f)]
        [field: SerializeField]
        public float MinPitchAngle { get; private set; } = -70f;

        [field: Tooltip("Верхний предел pitch в градусах. Положительное значение смотрит вниз.")]
        [field: Range(0f, 90f)]
        [field: SerializeField]
        public float MaxPitchAngle { get; private set; } = 70f;

        [field: Header("Scroll")]
        [field: Tooltip("На сколько метров меняется дистанция за один щелчок колеса. Вверх — ближе к цели.")]
        [field: Range(0.25f, 5f)]
        [field: SerializeField]
        public float ZoomSpeed { get; private set; } = 1f;

        [field: Tooltip("Ближняя дистанция, которую можно выбрать колесом.")]
        [field: Range(0f, 2f)]
        [field: SerializeField]
        public float MinDistance { get; private set; } = 1.5f;

        [field: Tooltip("Дальняя дистанция, которую можно выбрать колесом.")]
        [field: Range(2f, 10f)]
        [field: SerializeField]
        public float MaxDistance { get; private set; } = 10f;

        [field: Tooltip("Дистанция орбиты до первого щелчка колеса.")]
        [field: Range(0.5f, 10f)]
        [field: SerializeField]
        public float InitialZoom { get; private set; } = 5f;

        [field: Tooltip("Скорость, с которой текущая дистанция догоняет выбранную колесом. Follow использует ту же скорость.")]
        [field: Range(1f, 10f)]
        [field: SerializeField]
        public float TransitionSpeed { get; private set; } = 8f;

        [field: Header("Collision")]
        [field: Tooltip("Слои, которые считаются стеной. Слой игрока в маску не входит.")]
        [field: SerializeField]
        public LayerMask CollisionLayers { get; private set; }

        [field: Tooltip("Зазор между камерой и точкой удара о стену.")]
        [field: Range(0.2f, 1f)]
        [field: SerializeField]
        public float CollisionPadding { get; private set; } = 0.5f;

        [field: Tooltip("Секунды, за которые камера плавно отъезжает, когда стена больше не мешает.")]
        [field: Range(0.02f, 0.4f)]
        [field: SerializeField]
        public float ZoomSmoothTime { get; private set; } = 0.12f;
    }
}
