using UnityEngine;

namespace Sasha19.MainShared.Services
{
    public interface IComponentCacheHelper
    {
        bool TryCachedComponent<T>() where T : Component;

        bool TryGetCachedComponent<T>(out T component) where T : Component;

        void CacheByRef<T>(T component) where T : Component;

    }
}