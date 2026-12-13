using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Mario;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MarioToyValidation
{
    public static void Run()
    {
        var results=new List<string>();int failed=0;
        void Check(string name,bool pass,string detail="") {results.Add((pass?"PASS ":"FAIL ")+name+" "+detail);if(!pass)failed++;}
        var merge=typeof(MarioGame).GetMethod("MergeWebInput",BindingFlags.Static|BindingFlags.NonPublic);
        MarioInputFrame Frame(int held,int pressed,MarioInputFrame original=default)
        {object[] args={original,held,pressed};merge.Invoke(null,args);return (MarioInputFrame)args[0];}
        var f=Frame(2|16|32,16|32);
        Check("Three-finger run jump",f.direction.x==1&&f.jump&&f.fire&&f.jumpPressed&&f.firePressed);
        f=Frame(4|1,0);Check("Up-left diagonal",f.direction==new Vector2(-1,1));
        f=Frame(8,0);Check("Crouch and pipe",f.direction.y==-1);
        f=Frame(0,8);Check("Short menu direction tap retained",f.direction.y==-1);
        f=Frame(2,4);Check("Short vertical tap preserves held horizontal",f.direction==new Vector2(1,1));
        f=Frame(1|2|4|8,0);Check("Opposite directions cancel",f.direction==Vector2.zero);
        f=Frame(0,16);Check("Short jump tap retained",f.jumpPressed&&f.accept&&f.skip&&!f.jump);
        f=Frame(16|32,0);Check("Holding does not repeat menu confirm or fire",f.jump&&f.fire&&!f.accept&&!f.firePressed);
        f=Frame(0,32|64|128|256);Check("Return pause courses mute",f.cancel&&f.pause&&f.courses&&f.mute);
        f=Frame(0,0,new MarioInputFrame{direction=Vector2.right,jump=true,padConnected=true});
        Check("Idle touch preserves keyboard/gamepad",f.direction.x==1&&f.jump&&f.padConnected);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Toy validation");var game=root.AddComponent<MarioGame>();game.validationMode=true;game.Initialize();
        try{game.RunWebStartupAudit(Check);game.RunSettingsAudit(Check);game.RunRestartAudit(Check);game.RunMenuAudit(Check);game.RunCastleSceneryAudit(Check);}
        finally{UnityEngine.Object.DestroyImmediate(root);}
        string result=$"MARIO_TOY_INPUT_{(failed==0?"PASS":"FAIL")} checks={results.Count} errors={failed}";
        results.Add(result);Directory.CreateDirectory("Validation");File.WriteAllLines("Validation/toy-input-checks.txt",results);Debug.Log(result);
        EditorApplication.Exit(failed==0?0:1);
    }
}
