using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MinexXR.EditorTools
{
    /// <summary>
    /// Utilidades de editor para el boceto MINEX XR:
    /// abrir o regenerar la escena demo y registrarla en Build Settings.
    /// </summary>
    public static class MinexSceneBuilder
    {
        const string ScenePath = "Assets/MinexXR/Scenes/MinexXR_Demo.unity";

        [MenuItem("MINEX XR/Abrir escena demo")]
        public static void OpenDemoScene()
        {
            if (!File.Exists(ScenePath))
            {
                RegenerateDemoScene();
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath);
            EnsureInBuildSettings();
        }

        [MenuItem("MINEX XR/Regenerar escena demo")]
        public static void RegenerateDemoScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var app = new GameObject("MINEXXR_App");
            app.AddComponent<AppBootstrap>();

            Directory.CreateDirectory("Assets/MinexXR/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EnsureInBuildSettings();
            Debug.Log("[MINEX XR] Escena demo regenerada en " + ScenePath);
        }

        static void EnsureInBuildSettings()
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Any(s => s.path == ScenePath)) return;
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
