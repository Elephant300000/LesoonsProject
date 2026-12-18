using Lucky38.UnitReact.Core;
using Sasha19.MainShared;
using Sasha19.MainShared.Services;
using UnityEngine;


namespace Sasha.Entityes.Enemys
{
    internal sealed class EnemyCombat : IEnemyCombat
    {
        public EnemyCombat( 
            IComponentCacheHelper cache)
        { 
            _cache = cache;
        }

        public readonly IComponentCacheHelper _cache; 
        private float _range = 3;

        void IEnemyCombat.Attack(LayerMask target)
        {
            Transform myTr = null;
            _cache.TryGetCachedComponent(out myTr);
            var ray = new Ray(myTr.position, myTr.forward);
            var hit = new RaycastHit();
            
            if(Physics.Raycast(ray, out hit,_range,target))
            {
                FastEventHubSync.Publish(hit);
            }


        }
    }
    public interface IEnemyCombat
    {
        void Attack(LayerMask target);
    }



}
