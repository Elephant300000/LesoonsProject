using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Sasha19.Infrastructures.InputGame
{
    /// <summary>
    /// Reads the Look and Scroll actions from <see cref="PlayerInput"/>.
    /// </summary>
    public class CameraPlayerInput : IInitializable, ICameraPlayerInput
    {
        private PlayerInput _playerInput;
        private InputAction _onRotate;
        private InputAction _onScroll;

        public CameraPlayerInput(PlayerInput playerInput)
        {
            _playerInput = playerInput ?? throw new ArgumentNullException(nameof(playerInput));
        }
        public void Initialize()
        {
            if (_playerInput.actions == null)
                throw new ArgumentNullException(nameof(_playerInput.actions));

            _onRotate = _playerInput.actions["Look"];
            _onScroll = _playerInput.actions["Scroll"];
        }
        public Vector2 GetDelta()
        {
            return _onRotate.ReadValue<Vector2>();
        }
        public Vector2 GetScroll()
        {
            return _onScroll.ReadValue<Vector2>();
        }

    }

}
