using Lucky38.UnitReact.Core;
using Sasha19.MainShared.Configs;
using Sasha19.Shared.EventData;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Zenject;
namespace Sasha19.Entity.MyPlayer
{
    [RequireComponent(typeof (Rigidbody))]
    internal class PlayerFaced : MonoBehaviour, IInitializable
    {

        private IPlayerModel _playerModel;
        private IPlayerFacedProvaiderSet _facedProvaiderSet;

        [Inject]
        public void Construct(PlayerModel playerModel)
        {
            _playerModel = playerModel;
        }

        public IPlayerMovement PlayerMovement { get; private set; }
        public void Initialize()
        {
            _facedProvaiderSet.PlayerFacedSet(_playerModel);
        }

        [Inject]
        public void Construct(IPlayerFacedProvaiderSet facedProvaider)
        {
            _facedProvaiderSet = facedProvaider;
        }

    }

    internal class PlayerHp : IInitializable, IPlayerStatProvaider, IDamageRecipient, IDisposable
    {
        private readonly IPlayerModel _playerModel;
        private readonly IPlayerStatsConfig _playerStatsConfig;
        private readonly int _ownerId = 0;
        public float _currentHp { get; private set; }

        public float _maxHp { get; private set; }

        private IDisposable _damageSubscription;

        public PlayerHp(IPlayerModel playerModel, IPlayerStatsConfig playerStatsConfig)
        {
            _playerModel = playerModel;
            _playerStatsConfig = playerStatsConfig;
        }

        public void Initialize()
        {
            _currentHp = _playerModel.reactivePlayerData.Value.StatsState.CurrentHp;
            _maxHp = _playerStatsConfig.playerStats.MaxHp;
            _damageSubscription = FastEventHubRx.Receive<EnemyCombatData>().Where(data => data.OwnerId == _ownerId).Subscribe(DamageReceive);

        }

        void IDamageRecipient.TakeDamage(float changetHp)
        {

            var newPlData = _playerModel.reactivePlayerData.Value.With(new StatsState(_currentHp - changetHp, _maxHp));
            _playerModel.UpdatePlayerData(newPlData);
        }
        public void DamageReceive(EnemyCombatData data)
        {
            var receipient = data.Hit.collider.gameObject.GetComponent<IDamageRecipient>();
            if (receipient == null) return;
            receipient.TakeDamage(data.Damage);
        }

        public void Dispose()
        {
            _damageSubscription.Dispose();
        }
    }
    public interface IPlayerStatProvaider
    {
        float _currentHp { get; }

        float _maxHp { get; }
    }
    public interface IDamageRecipient
    {
        void TakeDamage(float changetHp);

    }
}