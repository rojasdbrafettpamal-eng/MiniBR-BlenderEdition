using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildScript
{
    public static void Android()
    {
        var sc = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        new GameObject("Game").AddComponent<Game>();
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(sc, "Assets/Scenes/Main.unity");
        PlayerSettings.companyName = "Mini"; PlayerSettings.productName = "MiniBR Blender Edition";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.mini.br.blenderedition");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        System.IO.Directory.CreateDirectory("Builds");
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Main.unity" },
            locationPathName = "Builds/MiniBR_BlenderEdition.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        if (r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
