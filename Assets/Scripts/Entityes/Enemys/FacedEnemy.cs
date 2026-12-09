using Sasha19.DataInterfases;
using UnityEngine;
using Zenject;
namespace Sasha.Entityes.Enemys
{
    internal class FacedEnemy : MonoBehaviour, IInitializable
    {
        public EnemyCombat EnemyCombat { get; private set; }
        public IEnemyCompenent EnemyCompenent { get; private set; }
        public IComponentCacheHelper Cache { get; private set; }// в констр

        [Inject]
        public void Construct(EnemyCombat enemyCombat, IEnemyCompenent enemyCompenent)
        {
            EnemyCompenent = enemyCompenent;
            Cache = EnemyCompenent.Cache;
            EnemyCombat = enemyCombat;
        }

        [SerializeField]
        private LayerMask _targetLayer;
        private void FixedUpdate()
        {
            EnemyCombat?.Attack(_targetLayer);
        }

        public void Initialize()
        {
            throw new System.NotImplementedException();
        }
    }
   
}
