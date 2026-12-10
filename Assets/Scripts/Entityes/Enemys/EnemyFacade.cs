using Sasha19.MainShared;
using Sasha19.MainShared.Services;
using UnityEngine;
using Zenject;
namespace Sasha.Entityes.Enemys
{
    internal class EnemyFacade : MonoBehaviour, IEnemyFacade
    {
        public IEnemyCombat EnemyCombat { get; private set; }
        public IEnemyCompenent EnemyCompenent { get; private set; }
        public IComponentCacheHelper Cache { get; private set; }

        [Inject]
        public void Construct(
            IEnemyCombat enemyCombat, 
            IEnemyCompenent enemyCompenent)
        {
            EnemyCompenent = enemyCompenent; 
            EnemyCombat = enemyCombat;
        }

        [SerializeField] private LayerMask _targetLayer;

        private void FixedUpdate()
        {
            EnemyCombat?.Attack(_targetLayer);
        }

    }
    public interface IEnemyFacade
    {
        IEnemyCombat EnemyCombat { get;  }
        IEnemyCompenent EnemyCompenent { get;}
        IComponentCacheHelper Cache { get; }
    }


}
