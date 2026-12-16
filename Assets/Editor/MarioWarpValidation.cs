using Mario;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MarioWarpValidation
{
    public static void Run()=>Validate(true);
    public static void RunPipeReturns()
    {
        Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Pipe return validation");var game=root.AddComponent<MarioGame>();game.validationMode=true;game.Initialize();
        int checks=0,errors=0;
        void Check(string n,bool pass,string detail){checks++;if(!pass)errors++;Debug.Log((pass?"PASS ":"FAIL ")+n+" "+detail);}
        try{game.RunPipeReturnAudit(Check);game.RunPassageAudit(Check);game.RunWaterPipeAudit(Check);}
        finally{Object.DestroyImmediate(root);}
        Debug.Log($"MARIO_PIPE_RETURN_{(errors==0?"PASS":"FAIL")} checks={checks} errors={errors}");
        EditorApplication.Exit(errors==0?0:1);
    }
    public static void RunCrouchJump()
    {
        Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Crouch jump validation");var game=root.AddComponent<MarioGame>();game.validationMode=true;game.Initialize();
        int checks=0,errors=0;
        void Check(string n,bool pass,string detail){checks++;if(!pass)errors++;Debug.Log((pass?"PASS ":"FAIL ")+n+" "+detail);}
        try{game.RunCrouchJumpAudit(Check);}
        finally{Object.DestroyImmediate(root);}
        Debug.Log($"MARIO_CROUCH_JUMP_{(errors==0?"PASS":"FAIL")} checks={checks} errors={errors}");
        EditorApplication.Exit(errors==0?0:1);
    }
    public static void RunWind()
    {
        Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Wind validation");var game=root.AddComponent<MarioGame>();game.validationMode=true;game.Initialize();
        int checks=0,errors=0;
        void Check(string n,bool pass,string detail){checks++;if(!pass)errors++;Debug.Log((pass?"PASS ":"FAIL ")+n+" "+detail);}
        try
        {
            game.RunWindAudit(Check);
            game.NewGame("J-7-3");game.player.X=738;game.player.Y=128;game.power=2;game.cameraX=626;game.RefreshVisuals();
            game.gameCamera.Render();var previous=RenderTexture.active;RenderTexture.active=game.gameCamera.targetTexture;
            var picture=new Texture2D(256,240,TextureFormat.RGBA32,false);
            try
            {
                picture.ReadPixels(new Rect(0,0,256,240),0,0);picture.Apply();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"mario-wind-preview.png"),picture.EncodeToPNG());
            }
            finally{RenderTexture.active=previous;Object.DestroyImmediate(picture);}
        }
        finally{Object.DestroyImmediate(root);}
        Debug.Log($"MARIO_WIND_{(errors==0?"PASS":"FAIL")} checks={checks} errors={errors}");
        EditorApplication.Exit(errors==0?0:1);
    }
    public static void RunSprings()
    {
        Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Spring validation");var game=root.AddComponent<MarioGame>();game.validationMode=true;game.Initialize();
        int checks=0,errors=0;
        void Check(string n,bool pass,string detail){checks++;if(!pass)errors++;Debug.Log((pass?"PASS ":"FAIL ")+n+" "+detail);}
        try{game.RunSpringAudit(Check);game.RunJapaneseSpringAudit(Check);game.RunAllSpringAudit(Check);game.RunWindAudit(Check);}
        finally{Object.DestroyImmediate(root);}
        Debug.Log($"MARIO_SPRING_{(errors==0?"PASS":"FAIL")} checks={checks} errors={errors}");
        EditorApplication.Exit(errors==0?0:1);
    }
    public static void BuildAndroid(){Validate(false);MarioAndroidBuild.Build();}
    public static void BuildToy(){Validate(false);MarioToyBuild.Build();}
    public static void RunWaterPipes()
    {
        Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Water pipe validation");var game=root.AddComponent<MarioGame>();game.validationMode=true;game.Initialize();
        int checks=0,errors=0;
        void Check(string n,bool pass,string detail){checks++;if(!pass)errors++;Debug.Log((pass?"PASS ":"FAIL ")+n+" "+detail);}
        try{game.RunWaterPipeAudit(Check);}
        finally{Object.DestroyImmediate(root);}
        Debug.Log($"MARIO_WATER_PIPE_{(errors==0?"PASS":"FAIL")} checks={checks} errors={errors}");
        EditorApplication.Exit(errors==0?0:1);
    }
    public static void RunJapanese53()
    {
        Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Japanese maze validation");var game=root.AddComponent<MarioGame>();game.validationMode=true;game.Initialize();
        int checks=0,errors=0;
        void Check(string n,bool pass,string detail){checks++;if(!pass)errors++;Debug.Log((pass?"PASS ":"FAIL ")+n+" "+detail);}
        try{game.RunJapanese53Audit(Check);game.RunJapaneseMazeAudit(Check);}
        finally{Object.DestroyImmediate(root);}
        Debug.Log($"MARIO_J53_{(errors==0?"PASS":"FAIL")} checks={checks} errors={errors}");
        EditorApplication.Exit(errors==0?0:1);
    }
    static void Validate(bool exit)
    {
        Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Warp validation");var game=root.AddComponent<MarioGame>();game.validationMode=true;game.Initialize();
        int count=0,failed=0;
        void Check(string n,bool p,string d=""){count++;if(!p)failed++;Debug.Log((p?"PASS ":"FAIL ")+n+" "+d);}
        try
        {
            game.RunWarpAudit(Check);
            game.RunPassageAudit(Check);
            game.RunPipeReturnAudit(Check);
            game.RunWaterPipeAudit(Check);
            game.RunJapanese53Audit(Check);
            game.RunJapaneseMazeAudit(Check);
            game.RunPresentationAudit(Check);
            game.RunGameplayAudit(Check);
            game.RunSpringAudit(Check);
            game.RunJapaneseSpringAudit(Check);
            game.RunAllSpringAudit(Check);
            game.RunWindAudit(Check);
            game.RunControlsAudit(Check);
            game.RunCrouchJumpAudit(Check);
            game.RunMenuAudit(Check);
            game.RunSettingsAudit(Check);
            game.RunRestartAudit(Check);
            game.RunSyobonAudit(Check,System.IO.Path.Combine(System.IO.Path.GetTempPath(),"MarioPassageSyobon"));
        }
        finally{Object.DestroyImmediate(root);}
        Debug.Log($"MARIO_WARP_{(failed==0?"PASS":"FAIL")} checks={count} errors={failed}");
        if(exit)EditorApplication.Exit(failed==0?0:1);
        else if(failed>0)throw new System.Exception("Passage validation failed: "+failed);
    }
}
