using Sasha.Entityes.Enemys;
using UnityEngine;
using Zenject;

public class EnemyInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<EnemyCompenent>().FromComponentInHierarchy().AsSingle();
        Container.BindInterfacesAndSelfTo<FacedEnemy>().FromComponentInHierarchy().AsSingle();
        Container.BindInterfacesAndSelfTo<EnemyCombat>().FromNew().AsSingle().NonLazy();
    }
}