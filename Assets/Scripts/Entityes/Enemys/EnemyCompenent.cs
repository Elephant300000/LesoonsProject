using Sasha19.DataInterfases;
using UnityEngine;
using Zenject;
namespace Sasha.Entityes.Enemys
{

    public class EnemyCompenent : MonoBehaviour, IEnemyCompenent
    {
        private Transform _myTr => transform;
        public IComponentCacheHelper Cache { get; private set; }
        private DiContainer _container;

        [Inject]
        private void Construct(DiContainer container)
        {
            _container = container;
            Cache = _container.Instantiate<ComponentCacheHelper>(new object[] { this });
            Cache.CacheByRef(transform);
        }
    }
    internal interface IEnemyCompenent
    {
        IComponentCacheHelper Cache { get; }
    }
}
