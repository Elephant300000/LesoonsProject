using Sasha19.MainShared;
using Sasha19.MainShared.Services;
using System;
using System.Collections.Generic;
using UnityEngine;
namespace Sasha.Entityes.Enemys
{
    public class ComponentCacheHelper : IComponentCacheHelper
    {
        public ComponentCacheHelper(Component owner)
        {
            _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        }

        private readonly Component _owner;
        private readonly Dictionary<Type, Component> _cache = new();

        bool IComponentCacheHelper.TryGetCachedComponent<T>(out T component)
        {
            var type = typeof(T);

            if (_cache.TryGetValue(type, out var cached) && cached is T typedComponent)
            {
                component = typedComponent;
                return true;
            }

            var foundComponent = _owner.GetComponentInChildren<T>(true);
            if (foundComponent != null)
            {
                _cache[type] = foundComponent;
                component = foundComponent;
                return true;
            }

            component = null;
            return false;
        }

        void IComponentCacheHelper.CacheByRef<T>(T component)
        {
            if (component != null)
            {
                _cache[typeof(T)] = component;
            }
        }

        bool IComponentCacheHelper.TryCachedComponent<T>()
        {
            var type = typeof(T);

            if (_cache != null && !_cache.TryGetValue(type, out var cachedComponent))
            {
                cachedComponent = _owner.GetComponentInChildren<T>(true);
                if (cachedComponent != null)
                {
                    _cache[type] = cachedComponent;
                    return true;
                }
            }
            return false;
        }
    }

}
