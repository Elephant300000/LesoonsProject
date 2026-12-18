using Sasha19.Enums;
using Sasha19.GameBootstrapper;
using Sasha19.MainCamera;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class FirstLocationSceneInstaller : MonoInstaller
{
    [SerializeField]
    private PlayerInput inputActions;
    public override void InstallBindings()
    {
        CameraPlayerInstaller.Install(Container);
        PlayerInstaller.Install(Container);
        SceneBotsrappInstaller.Install(Container);
        Container.Bind<PlayerInput>().FromInstance(inputActions).AsSingle();
        Container.Bind<IBootstrappStep>().WithId(SystemsGameStepType.PostLoadStep).To<SpawnerTestStep>().FromComponentInHierarchy().AsSingle();
    }
}