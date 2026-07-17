using Project.Prototype;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project.Editor
{
    public static class PrototypeSceneMenu
    {
        [MenuItem("Project/Prototype/Create Learning Software Prototype")]
        public static void CreatePrototype()
        {
            GameObject existing = GameObject.Find("LearningSoftwarePrototype");
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }

            GameObject root = new GameObject("LearningSoftwarePrototype");
            PrototypeUiBuilder builder = root.AddComponent<PrototypeUiBuilder>();
            builder.Build();
            Selection.activeGameObject = root;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }
    }
}
