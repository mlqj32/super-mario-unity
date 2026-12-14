using Mario;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MarioWarpValidation
{
    public static void Run()=>Validate(true);
    public static void BuildAndroid(){Validate(false);MarioAndroidBuild.Build();}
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
            game.RunPresentationAudit(Check);
            game.RunGameplayAudit(Check);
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
