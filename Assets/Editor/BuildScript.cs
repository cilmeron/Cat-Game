using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Command line: Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod BuildScript.Configure
//               Unity.exe ... -executeMethod BuildScript.BuildAab  (needs keystore env vars, see below)
public static class BuildScript
{
    const string PackageName = "com.HahahaBrilliant.com.unity.CatGame";

    public static void Configure()
    {
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageName);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64; // Play requires 64-bit
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)35;
        PlayerSettings.Android.bundleVersionCode = 2;
        PlayerSettings.bundleVersion = "0.2";
        EditorUserBuildSettings.buildAppBundle = true;
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Configured for Android " + PackageName);
    }

    public static void BuildAab()
    {
        Configure();
        // Keystore info comes from environment variables so no secrets are stored in the project.
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = Environment.GetEnvironmentVariable("CAT_KEYSTORE");
        PlayerSettings.Android.keystorePass = Environment.GetEnvironmentVariable("CAT_KEYSTORE_PASS");
        PlayerSettings.Android.keyaliasName = Environment.GetEnvironmentVariable("CAT_KEY_ALIAS");
        PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("CAT_KEY_PASS");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = "Builds/CatGame.aab",
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }
}
