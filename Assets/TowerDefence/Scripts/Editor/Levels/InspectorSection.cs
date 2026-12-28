using UnityEditor;

namespace TowerDefence.Scripts.Editor.Levels
{
    internal static class InspectorSection
    {
        private const string KeyPrefix = "TowerDefence.LevelConfig.";

        public static bool Draw(string title)
        {
            string key = KeyPrefix + title;
            bool isOpen = EditorPrefs.GetBool(key, true);

            EditorGUILayout.Space();
            bool newValue = EditorGUILayout.Foldout(isOpen, title, true, EditorStyles.foldoutHeader);
            if (newValue != isOpen)
                EditorPrefs.SetBool(key, newValue);

            return newValue;
        }
    }
}
