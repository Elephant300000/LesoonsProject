using Lucky38.UnitReact.Core;
using Sasha19.DataInterfases;
using UnityEngine;
namespace Sasha.Entityes.Enemys
{
    internal sealed class EnemyCombat
    {
        private readonly FacedEnemy _faced;
        private float _range = 3;
        public EnemyCombat(FacedEnemy faced)
        {
            _faced = faced;
        }

        public void Attack(LayerMask target)
        {
            Transform myTr = null;
            _faced.Cache.TryGetCachedComponent(out myTr);
            var ray = new Ray(myTr.position, myTr.forward);
            var hit = new RaycastHit();
            
            if(Physics.Raycast(ray, out hit,_range,target))
            {
                FastEventHubSync.Publish(hit);
            }
            
            
        }
    }
   
}
