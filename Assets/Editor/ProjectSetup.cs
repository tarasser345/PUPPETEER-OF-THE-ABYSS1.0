using System.IO;
using Abyss;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class ProjectSetup
{
    static ProjectSetup() { EditorApplication.delayCall += Ensure; }
    static void Ensure()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        const string path = "Assets/Scenes/Theatre.unity";
        if (!File.Exists("Assets/Resources/Balance.asset"))
        {
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<Balance>(), "Assets/Resources/Balance.asset"); AssetDatabase.SaveAssets();
        }
        if (!File.Exists(path))
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, path);
        }
        if (EditorBuildSettings.scenes.Length == 0) EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        PlayerSettings.productName = "Puppeteer of the Abyss";
        PlayerSettings.companyName = "taraseev";
        PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
    }

    [MenuItem("Puppeteer/Собрать Windows")]
    public static void BuildWindows()
    {
        Ensure();
        Directory.CreateDirectory("Build/Windows");
        var report = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Theatre.unity" }, "Build/Windows/Puppeteer.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Windows build failed");
    }
}
