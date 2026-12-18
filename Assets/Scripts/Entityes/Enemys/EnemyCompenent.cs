using Sasha19.MainShared;
using Sasha19.MainShared.Services;
using UnityEngine;
using Zenject;


namespace Sasha.Entityes.Enemys
{

    public class EnemyCompenent : MonoBehaviour, IEnemyCompenent
    {
        private Transform _myTr => transform;
        public IComponentCacheHelper СacheComponent { get; private set; } 

        [Inject]
        public void Construct(IComponentCacheHelper cacheComponent)
        {
            СacheComponent = cacheComponent;
            СacheComponent.CacheByRef(transform);
        }
    }
    public interface IEnemyCompenent
    {
        IComponentCacheHelper СacheComponent { get; }
    }
}
