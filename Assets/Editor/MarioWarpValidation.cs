using Mario;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MarioWarpValidation
{
    public static void Run()=>Validate(true);
    public static void RunSprings()
    {
        Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Spring validation");var game=root.AddComponent<MarioGame>();game.validationMode=true;game.Initialize();
        int checks=0,errors=0;
        void Check(string n,bool pass,string detail){checks++;if(!pass)errors++;Debug.Log((pass?"PASS ":"FAIL ")+n+" "+detail);}
        try{game.RunSpringAudit(Check);game.RunJapaneseSpringAudit(Check);game.RunAllSpringAudit(Check);game.RunSpringDriftAudit(Check);}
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
            game.RunWaterPipeAudit(Check);
            game.RunJapanese53Audit(Check);
            game.RunJapaneseMazeAudit(Check);
            game.RunPresentationAudit(Check);
            game.RunGameplayAudit(Check);
            game.RunSpringAudit(Check);
            game.RunJapaneseSpringAudit(Check);
            game.RunAllSpringAudit(Check);
            game.RunSpringDriftAudit(Check);
            game.RunControlsAudit(Check);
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
