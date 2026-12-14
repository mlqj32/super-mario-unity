using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MarioAndroidBuild
{
    [MenuItem("Mario/Build Android APK")]
    public static void Build()
    {
        if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android))
            throw new Exception("Install Android Build Support, SDK, NDK and OpenJDK.");
        string originalName=PlayerSettings.productName;
        PlayerSettings.productName="超级马里奥选关版";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.mlqj32.supermario");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64|AndroidArchitecture.ARMv7;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3});
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android,ManagedStrippingLevel.Low);
        PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Branding/ToyGamepad.png")});
        EditorUserBuildSettings.buildAppBundle=false;
        EditorUserBuildSettings.development=false;
        // Shipping always starts at the title, even if an editor preview saved direct play.
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
        var game=UnityEngine.Object.FindFirstObjectByType<Mario.MarioGame>();
        if(game.startImmediately){game.startImmediately=false;EditorSceneManager.SaveScene(scene);}
        Directory.CreateDirectory("Builds/Android");
        AssetDatabase.SaveAssets();
        try
        {
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{"Assets/Scenes/Main.unity"},target=BuildTarget.Android,
            locationPathName="Builds/Android/超级马里奥选关版.apk",options=BuildOptions.None});
        string result=$"MARIO_ANDROID_BUILD_{(report.summary.result==BuildResult.Succeeded?"PASS":"FAIL")} errors={report.summary.totalErrors} bytes={report.summary.totalSize}";
        Debug.Log(result);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception(result);
        }
        finally{PlayerSettings.productName=originalName;AssetDatabase.SaveAssets();}
    }
}
