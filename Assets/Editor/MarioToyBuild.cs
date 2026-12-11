using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class MarioToyBuild
{
    [MenuItem("Mario/Build Bilibili Toy WebGL")]
    public static void Build()
    {
        if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL,BuildTarget.WebGL))
            throw new Exception("Install Unity WebGL Build Support first.");
        PlayerSettings.WebGL.template="PROJECT:MarioToy";
        PlayerSettings.productName="超级马里奥Toy选关版";
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Branding/ToyGamepad.png");
        if(icon==null)throw new Exception("Missing Toy gamepad icon; run Tools/generate-toy-icon.py.");
        PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{icon});
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback=false;
        PlayerSettings.WebGL.dataCaching=false;
        PlayerSettings.WebGL.initialMemorySize=128;
        PlayerSettings.WebGL.maximumMemorySize=1024;
        PlayerSettings.WebGL.exceptionSupport=WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.WebGL.debugSymbolMode=WebGLDebugSymbolMode.Off;
        PlayerSettings.SetManagedStrippingLevel(UnityEditor.Build.NamedBuildTarget.WebGL,ManagedStrippingLevel.Low);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL,new[]{UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3});
        PlayerSettings.runInBackground=false;
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{"Assets/Scenes/Main.unity"},locationPathName="Builds/Toy",target=BuildTarget.WebGL,options=BuildOptions.None});
        string result=$"MARIO_TOY_BUILD_{(report.summary.result==BuildResult.Succeeded?"PASS":"FAIL")} errors={report.summary.totalErrors} warnings={report.summary.totalWarnings} bytes={report.summary.totalSize}";
        Directory.CreateDirectory("Validation");File.WriteAllText("Validation/toy-build-result.txt",result);Debug.Log(result);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception(result);
    }
}
