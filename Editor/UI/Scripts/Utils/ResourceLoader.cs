using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace skner.Soundtrack.Editor.Utils
{
    public static class ResourceLoader
    {

        private static readonly Dictionary<string, Object> _cache = new();

        /// <summary>
        /// Loads and caches an asset of type <typeparamref name="T"/> by GUID.
        /// </summary>
        public static T Load<T>(string guid) where T : Object
        {
            if (_cache.TryGetValue(guid, out var cached) && cached is T typed && typed != null)
                return typed;

            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogWarning($"GUID '{guid}' could not be resolved to a valid path.");
                return null;
            }

            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                _cache[guid] = asset;

            return asset;
        }

    }
}
