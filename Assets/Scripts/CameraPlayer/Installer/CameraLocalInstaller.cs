using Sasha.Entityes.Enemys;
using Sasha19.Infrastructures.InputGame;
using Sasha19.MainShared.Configs;
using Sasha19.MyCamera;
using UnityEngine;
using Zenject;

namespace Sasha19.MainCamera
{
    /// <summary>
    /// Binds the camera facade, collision, input, mouse command and drive on the camera context.
    /// </summary>
    internal sealed class CameraLocalInstaller : MonoInstaller
    {
        [SerializeField] private CameraComponentFacade _cameraComponent;
        [SerializeField] private CinemaCameraCollision _cameraCollision;
        [SerializeField] private CameraPropertySettings _cameraSettings; 

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<CameraPropertySettings>().FromInstance(_cameraSettings).AsSingle(); 
            Container.BindInterfacesAndSelfTo<CameraComponentFacade>().FromInstance(_cameraComponent).AsSingle();  
            Container.BindInterfacesAndSelfTo<CinemaCameraCollision>().FromInstance(_cameraCollision).AsSingle(); 


            Container.BindInterfacesAndSelfTo<ComponentCacheHelper>().FromNew().AsSingle().WithArguments(_cameraComponent); 
            Container.BindInterfacesAndSelfTo<CameraPlayreDrive>().FromNew().AsSingle(); 
            Container.BindInterfacesAndSelfTo<CameraPlayerInput>().FromNew().AsSingle(); 
            Container.BindInterfacesAndSelfTo<CameraMouseInputCommand>().FromNew().AsSingle();

        }
    }

}