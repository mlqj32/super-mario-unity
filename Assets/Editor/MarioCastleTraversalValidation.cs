using System;
using System.IO;
using System.Linq;
using Mario;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MarioCastleTraversalValidation
{
    public static void Focused()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Castle focused checks");var g=root.AddComponent<MarioGame>();g.validationMode=true;g.Initialize();
        var lines=new System.Collections.Generic.List<string>();int failed=0;
        void Check(string n,bool p,string d){lines.Add(((p?"PASS ":"FAIL ")+n+" "+d).TrimEnd());if(!p)failed++;}
        try{g.RunJapaneseMazeAudit(Check);g.RunRestartAudit(Check);g.RunMazeAudit(Check);}
        finally{UnityEngine.Object.DestroyImmediate(root);}
        File.WriteAllLines("Validation/CastleTraversal/focused.txt",lines);
        Debug.Log($"CASTLE_FOCUSED checks={lines.Count} failed={failed}");
        if(failed>0)throw new Exception("Castle focused audit failed: "+failed);
    }
    public static void ReplayAll()
    {
        Focused();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Castle replay validation");var g=root.AddComponent<MarioGame>();g.validationMode=true;g.Initialize();
        int failed=0;
        try{foreach(string prefix in new[]{"","J-"})for(int world=1;world<=8;world++)if(!g.ReplayCastleRoute(prefix+world+"-4","Validation/CastleTraversal"))failed++;}
        finally{UnityEngine.Object.DestroyImmediate(root);}
        Debug.Log("CASTLE_ALL_REPLAY failed="+failed);if(failed>0)throw new Exception("Castle replay failures: "+failed);
    }
    public static void Run()
    {
        Focused();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Castle traversal validation");var g=root.AddComponent<MarioGame>();g.validationMode=true;g.Initialize();
        string selection=Environment.GetEnvironmentVariable("MARIO_CASTLE_IDS")??"1-4";
        try{
            foreach(string id in selection.Split(','))if(!g.TryRelatedCastleRoute(id,"Validation/CastleTraversal"))g.FindCastleRoute(id,"Validation/CastleTraversal",id.EndsWith("8-4")?7200:4200);
        }finally{UnityEngine.Object.DestroyImmediate(root);}
    }
}
