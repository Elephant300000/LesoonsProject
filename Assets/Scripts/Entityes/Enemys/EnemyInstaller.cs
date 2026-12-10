using Sasha.Entityes.Enemys;
using Sasha19.MainShared;
using System;
using UnityEngine;
using Zenject;

public sealed class EnemyInstaller : MonoInstaller
{
    [SerializeField] private EnemyCompenent _enemyComponent;
    [SerializeField] private EnemyFacade _enemyFacade;
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<EnemyCompenent>().FromInstance(_enemyComponent).AsSingle();

        Container.BindInterfacesAndSelfTo<EnemyFacade>().FromInstance(_enemyFacade).AsSingle();

        Container.BindInterfacesAndSelfTo<ComponentCacheHelper>().FromNew().AsSingle().WithArguments(_enemyComponent);
        Container.BindInterfacesAndSelfTo<EnemyCombat>().FromNew().AsSingle();
    }
}