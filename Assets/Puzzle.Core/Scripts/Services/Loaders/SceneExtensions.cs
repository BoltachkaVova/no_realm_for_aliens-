using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Puzzle.Core.Scripts.Services.Loaders
{
    public static class SceneExtensions
    {
        public static T FindInScene<T>(this Scene scene) where T : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var component = root.GetComponentInChildren<T>(true);
                if (component != null)
                    return component;
            }
            throw new InvalidOperationException($"{typeof(T).Name} not found in {scene.name}");
        }
    }
}