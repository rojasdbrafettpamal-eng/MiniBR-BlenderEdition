using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildScript
{
    static string ProjectPath(string relativePath)
    {
        return System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath).FullName, relativePath);
    }

    static void RestoreSplitBinary(string prefix, string target)
    {
        if (System.IO.File.Exists(target)) return;
        var parts = System.IO.Directory.GetFiles(ProjectPath("BlenderSource"), prefix + ".part*");
        System.Array.Sort(parts, System.StringComparer.Ordinal);
        if (parts.Length == 0) throw new System.IO.FileNotFoundException("Missing Blender source parts for " + target);
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(target));
        using (var output = new System.IO.FileStream(target, System.IO.FileMode.Create, System.IO.FileAccess.Write))
        {
            foreach (var part in parts)
            {
                using (var input = System.IO.File.OpenRead(part)) input.CopyTo(output);
            }
        }
    }

    public static void Android()
    {
        // The GitHub repository stores large binary assets in deterministic chunks;
        // restore them only after Unity Builder's clean-branch check has passed.
        RestoreSplitBinary("MiniBR_Original_Assets.blend", ProjectPath("BlenderSource/MiniBR_Original_Assets.blend"));
        RestoreSplitBinary("BR_Fighter.fbx", ProjectPath("Assets/Models/Resources/Fighters/BR_Fighter.fbx"));
        if (!System.IO.File.Exists(ProjectPath("Assets/Models/Resources/Environment/BR_Tree.fbx")))
            throw new System.IO.FileNotFoundException("Missing Blender-made tree model FBX");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        var sc = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        new GameObject("Game").AddComponent<Game>();
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(sc, "Assets/Scenes/Main.unity");
        PlayerSettings.companyName = "Mini"; PlayerSettings.productName = "MiniBR Blender Edition";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.mini.br.blenderedition");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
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
