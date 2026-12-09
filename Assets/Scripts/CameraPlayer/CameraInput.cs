using Lucky38.UnitReact.Core;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class CameraInput : IInitializable, ICameraInput
{
    private PlayerInput _playerInput;
    private InputAction _onRotate;
    private InputAction _onScroll;
    
    public CameraInput(PlayerInput playerInput)
    {
        _playerInput = playerInput;
    }
    public void Initialize()
    {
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

internal interface ICameraInput
{
    Vector2 GetDelta();
    Vector2 GetScroll();
}
//public struct ZoomEventData
//{
//    public ZoomEventData(Vector2 zoom)
//    {        
//        Zoom = zoom;
//    }

//    public Vector2 Zoom { get;}
//} 
//public struct DeltaEventData
//{
//    public DeltaEventData(Vector2 scroll)
//    {
//        DeltaMouse = scroll;
//    }

//    public Vector2 DeltaMouse { get;}
//}    