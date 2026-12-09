using UnityEngine;
namespace Sasha19.Shared.EventData
{
    public readonly struct EnemyCombatData
    {
        public readonly RaycastHit Hit;
        public readonly float Damage;
        public readonly int OwnerId;
       
        public EnemyCombatData(RaycastHit hit, float damage, int ownerId)
        {
            Hit = hit;
            Damage = damage;
            OwnerId = ownerId;
        }
    }
}