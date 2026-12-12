#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using UnityEngine;

namespace Mario
{
    public sealed partial class MarioGame
    {
        static readonly BindingFlags RouteFields=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        static readonly FieldInfo[] RouteStateFields=typeof(MarioGame).GetFields(RouteFields).Where(f=>!f.IsInitOnly&&(f.FieldType.IsValueType||f.FieldType==typeof(string)||f.FieldType==typeof(Actor))).ToArray();
        static readonly FieldInfo[] RouteMotorFields=typeof(ClassicMotor).GetFields(RouteFields);
        static readonly Action<Actor,Actor> RouteCopyActor=MakeActorCopier();
        static Action<Actor,Actor> MakeActorCopier()
        {
            var a=Expression.Parameter(typeof(Actor));var b=Expression.Parameter(typeof(Actor));
            return Expression.Lambda<Action<Actor,Actor>>(Expression.Block(typeof(Actor).GetFields().Select(f=>Expression.Assign(Expression.Field(b,f),Expression.Field(a,f)))),a,b).Compile();
        }
        sealed class RouteSnapshot
        {
            readonly MarioGame g;readonly object[] values,motor;readonly Actor[] originals,copies;
            readonly HashSet<Actor> set;
            public RouteSnapshot(MarioGame game)
            {
                g=game;values=RouteStateFields.Select(f=>f.GetValue(g)).ToArray();motor=RouteMotorFields.Select(f=>f.GetValue(g.player)).ToArray();
                originals=g.actors.ToArray();set=new HashSet<Actor>(originals);copies=originals.Select(a=>{var c=new Actor();RouteCopyActor(a,c);c.data=a.data.Copy();return c;}).ToArray();
            }
            public void Restore()
            {
                foreach(var a in g.actors)if(!set.Contains(a)&&a.visual!=null)UnityEngine.Object.DestroyImmediate(a.visual.gameObject);
                for(int i=0;i<values.Length;i++)RouteStateFields[i].SetValue(g,values[i]);
                for(int i=0;i<motor.Length;i++)RouteMotorFields[i].SetValue(g.player,motor[i]);
                g.actors.Clear();
                for(int i=0;i<originals.Length;i++){
                    var a=originals[i];RouteCopyActor(copies[i],a);a.data=copies[i].data.Copy();
                    if(a.visual==null){var v=new GameObject(a.data.type+" / route restore");v.transform.SetParent(g.stageRoot);a.visual=v.AddComponent<PixelVisual>();copies[i].visual=a.visual;}
                    g.actors.Add(a);
                }
                g.UpdateCamera();
            }
        }
        [Serializable] public class CastleRouteResult
        {public string level,phase,reason;public bool pass;public int frames,location;public float x,y;public List<string> events=new List<string>();}
        struct RouteAction {public int delay,hold,horizontal,backup,repeat,turn,pause;public bool run,down;}
        int routeWaypoint;
        Vector2 RouteTarget()
        {
            if(level.id=="8-4"){
                if(location==2&&routeWaypoint<2){
                    var block=actors.FirstOrDefault(a=>a.data.type=="Block"&&a.x==560);
                    if(block!=null){
                        if(player.grounded&&player.Y>=64&&player.X>540)routeWaypoint=2;
                        else return new Vector2(562,64);
                    }
                }
                int destination=location<=1?2:location==2?3:location==3?4:location==4?5:-1;
                var pipe=actors.FirstOrDefault(a=>destination>=0&&a.data.targetLocation==destination&&a.data.type.StartsWith("Pipe"));
                if(pipe!=null)return new Vector2(pipe.x+pipe.w/2-6,pipe.data.type.Contains("Horizontal")?pipe.y+8:pipe.Top);
            }
            if(level.id=="J-8-4"){
                if(location==0&&routeWaypoint==0){
                    if(player.grounded&&player.X>=646&&player.X<656)routeWaypoint=1;
                    else return new Vector2(650,16);
                }
                if(location==1&&player.X<480)return new Vector2(500,96);
                if(location==5){
                    if(routeWaypoint==0&&player.grounded&&player.Y==96&&player.X>=1440)routeWaypoint=1;
                    if(routeWaypoint==1&&player.X>=1472&&player.Y<=64)routeWaypoint=2;
                    if(routeWaypoint==0)return new Vector2(1460,96);
                    if(routeWaypoint==1)return new Vector2(1475,48);
                }
                if(location==3&&player.X<4608&&routeWaypoint<40){
                    if(player.grounded&&player.Y==48&&player.X>=4528&&player.X<4576)routeWaypoint=31;
                    if(player.grounded&&player.Y==64&&player.X>=4576)routeWaypoint=40;
                    if(routeWaypoint<31)return new Vector2(4548,48);
                    if(routeWaypoint==31)return new Vector2(4590,64);
                }
                var checkpoint=actors.FirstOrDefault(a=>a.data.type=="LoopGate"&&a.x==2560&&!a.triggered);
                if(location==2&&checkpoint!=null)return new Vector2(2570,0);
                if(location==2&&player.X<2640){
                    if(routeWaypoint<10)routeWaypoint=10;
                    if(routeWaypoint==10&&player.grounded&&player.X>=2578)routeWaypoint=11;
                    if(routeWaypoint==11&&player.grounded&&player.Y==64&&player.X<2576)routeWaypoint=12;
                    if(routeWaypoint==10)return new Vector2(2580,0);
                    if(routeWaypoint==11)return new Vector2(2562,64);
                }
                int destination=location==0?1:location==1?5:location==5?2:location==2?3:-1;
                var pipe=actors.FirstOrDefault(a=>destination>=0&&a.data.targetLocation==destination&&a.x>player.X-20&&a.data.type.StartsWith("Pipe"));
                if(pipe!=null)return new Vector2(pipe.x+pipe.w/2-6,pipe.data.type.Contains("Side")?pipe.y+8:pipe.Top);
            }
            var gate=actors.Where(a=>a.data.type=="LoopGate"&&!a.triggered&&a.x>player.X-4).OrderBy(a=>a.x).FirstOrDefault();
            if(level.id=="J-6-4"&&gate!=null&&gate.x==1280){
                if(routeWaypoint==0&&player.grounded&&player.Y==64&&player.X>=938&&player.X<952)routeWaypoint=1;
                if(routeWaypoint==1&&player.grounded&&player.Y==128)routeWaypoint=2;
                if(routeWaypoint==0)return new Vector2(945,64);
                if(routeWaypoint==1)return new Vector2(982,128);
            }
            if(level.id=="J-6-4"&&gate!=null&&gate.x==2304&&player.X<2048)return new Vector2(2030,0);
            if(gate!=null)return new Vector2(gate.x+10,gate.data.begin);
            var pass=actors.Where(a=>a.data.type=="SectionPass"&&!sectionPassed&&a.x+a.w>player.X+12).OrderBy(a=>a.x).FirstOrDefault();
            if(level.id=="4-4"&&pass!=null&&pass.y>64&&player.X<pass.x-600)return new Vector2(pass.x-624,112);
            if(level.id=="4-4"&&pass!=null&&pass.y<32){
                float origin=pass.x-720;
                if(routeWaypoint==0&&player.X>=origin+250&&player.Y>=112)routeWaypoint=1;
                if(routeWaypoint==1&&player.X>=origin+292&&player.Y<=64)routeWaypoint=2;
                if(routeWaypoint==2&&player.Y<16&&player.X>origin+225)routeWaypoint=3;
                if(routeWaypoint==0)return new Vector2(origin+260,112);
                if(routeWaypoint==1)return new Vector2(origin+302,48);
                if(routeWaypoint==2)return new Vector2(origin+241,0);
            }
            if(level.id=="J-4-4"&&player.X>1200&&player.X<1320&&player.Y<80)return new Vector2(1298,80);
            if(level.id=="J-7-4"&&player.X>1200&&routeWaypoint<3){
                if(routeWaypoint==0&&player.X>=1312)routeWaypoint=1;
                if(routeWaypoint==1&&player.grounded&&player.Y==48)routeWaypoint=2;
                if(routeWaypoint==2&&player.grounded&&player.Y>=112)routeWaypoint=3;
                if(routeWaypoint==0)return new Vector2(1315,0);
                if(routeWaypoint==1)return new Vector2(1282,48);
                if(routeWaypoint==2)return new Vector2(1330,112);
            }
            if(pass!=null)return new Vector2(pass.x+pass.w/2,pass.y+4);
            var axe=actors.FirstOrDefault(a=>a.data.type=="CastleAxe");
            return axe!=null?new Vector2(axe.x,axe.y):new Vector2(player.X+500,player.Y);
        }
        Controls RouteInput(RouteAction action,int tick,bool previous)
        {
            int t=action.repeat>0?tick%action.repeat:tick;
            bool jump=t>=action.delay&&t<action.delay+action.hold;
            return new Controls{horizontal=tick<action.pause?0:action.turn>0&&tick<action.turn?1:tick<action.backup?-1:action.horizontal,run=action.run,down=action.down,jump=jump,jumpPressed=jump&&!previous,firePressed=power==3&&tick%18==0};
        }
        public bool TryRelatedCastleRoute(string id,string output)
        {
            string[] candidates=id=="5-4"?new[]{"1-4","2-4","3-4","6-4"}:id=="J-2-4"?new[]{"J-1-4"}:Array.Empty<string>();
            foreach(string source in candidates){
                string path=Path.Combine(output,source+"-inputs.txt");if(!File.Exists(path))continue;
                var inputs=File.ReadAllLines(path).Select(ParseCastleInput).ToArray();
                for(int delay=0;delay<=180;delay+=6){
                    frame=0;NewGame(id);var replay=new List<Controls>();
                    for(int i=0;i<delay;i++){Step(default);replay.Add(default);}
                    foreach(var input in inputs){Step(input);replay.Add(input);if(phase!=GamePhase.Playing)break;}
                    if(phase!=GamePhase.Castle)continue;
                    var result=new CastleRouteResult{level=id,pass=true,phase=phase.ToString(),reason="input-only related route replay",frames=replay.Count,location=location,x=player.X,y=player.Y};
                    File.WriteAllText(Path.Combine(output,id+".json"),JsonUtility.ToJson(result,true));
                    File.WriteAllLines(Path.Combine(output,id+"-inputs.txt"),replay.Select(c=>$"{c.horizontal},{(c.run?1:0)},{(c.jump?1:0)},{(c.jumpPressed?1:0)},{(c.down?1:0)}"));
                    Debug.Log("CASTLE_ROUTE_RESULT "+JsonUtility.ToJson(result));return true;
                }
            }
            return false;
        }
        static Controls ParseCastleInput(string row)
        {var x=row.Split(',').Select(int.Parse).ToArray();return new Controls{horizontal=x[0],run=x[1]!=0,jump=x[2]!=0,jumpPressed=x[3]!=0,down=x[4]!=0};}
        public bool ReplayCastleRoute(string id,string output)
        {
            var result=new CastleRouteResult{level=id};frame=0;NewGame(id);
            trace=m=>result.events.Add(result.frames+": "+m);
            foreach(var input in File.ReadAllLines(Path.Combine(output,id+"-inputs.txt")).Select(ParseCastleInput)){
                Step(input);result.frames++;if(phase!=GamePhase.Playing)break;
            }
            result.pass=phase==GamePhase.Castle;result.x=player.X;result.y=player.Y;result.location=location;
            if(result.pass){

                for(int wait=0;wait<1800&&level.id==id&&phase!=GamePhase.Victory;wait++)Step(default);
                string next=(id.StartsWith("J-")?"J-":"")+(int.Parse(id[id.Length-3].ToString())+1)+"-1";
                result.pass=id.EndsWith("8-4")?phase==GamePhase.Victory:level.id==next&&phase==GamePhase.Playing;
            }
            result.phase=phase.ToString();result.events.Add("Exit: "+level.id+" "+phase);
            result.reason=result.pass?"fresh input-only replay and castle exit passed":"replay or exit failed";
            File.WriteAllText(Path.Combine(output,id+".json"),JsonUtility.ToJson(result,true));
            trace=null;
            Debug.Log("CASTLE_REPLAY_RESULT "+JsonUtility.ToJson(result));return result.pass;
        }
        public CastleRouteResult FindCastleRoute(string id,string output,int limit=3600)
        {
            Directory.CreateDirectory(output);frame=0;routeWaypoint=0;NewGame(id);var result=new CastleRouteResult{level=id};
            var inputs=new List<Controls>();
            trace=m=>result.events.Add(inputs.Count+": "+m);
            if(id=="J-8-4"&&Environment.GetEnvironmentVariable("MARIO_CASTLE_RESUME")!="1"&&int.TryParse(Environment.GetEnvironmentVariable("MARIO_CASTLE_DELAY"),out int openingDelay))
                for(int i=0;i<openingDelay;i++){Step(default);inputs.Add(default);}
            bool priorJump=false;int stall=0;float lastX=player.X;int lastLocation=location;
            string prefix=Path.Combine(output,id+"-inputs.txt");
            if((id=="4-4"||id=="8-4"||id=="J-4-4"||id=="J-6-4"||id=="J-7-4"||id=="J-8-4"&&Environment.GetEnvironmentVariable("MARIO_CASTLE_RESUME")=="1")&&File.Exists(prefix)){
                foreach(var c in File.ReadAllLines(prefix).Select(ParseCastleInput)){
                    if(id=="4-4"&&player.X>1400||id=="8-4"&&location==5||id=="J-4-4"&&player.X>1200||id=="J-6-4"&&player.X>800||id=="J-7-4"&&player.X>=1312||id=="J-8-4"&&location==3&&player.X>=4432)break;
                    Step(c);inputs.Add(c);priorJump=c.jump;
                    if(phase!=GamePhase.Playing)break;
                }
            }
            if(id=="8-4"&&location==5&&int.TryParse(Environment.GetEnvironmentVariable("MARIO_CASTLE_DELAY"),out int pause))
                for(int i=0;i<pause;i++){Step(default);inputs.Add(default);priorJump=false;}
            for(int frameIndex=inputs.Count;frameIndex<limit;){
                if(phase==GamePhase.Castle||phase==GamePhase.Clear||phase==GamePhase.Victory){result.pass=true;break;}
                if(phase!=GamePhase.Playing){result.reason="death";break;}
                if(inTransport){var c=default(Controls);Step(c);inputs.Add(c);frameIndex++;priorJump=false;continue;}
                if(id=="J-8-4"&&location==2&&routeWaypoint<30&&player.X>=3700){
                    if(player.X<3836){var run=new Controls{horizontal=1,run=true};Step(run);inputs.Add(run);frameIndex++;priorJump=false;continue;}
                    for(int tick=0;tick<65&&phase==GamePhase.Playing;tick++){
                        var leap=new Controls{horizontal=1,run=true,jump=tick<38,jumpPressed=tick==0&&!priorJump};
                        Step(leap);inputs.Add(leap);frameIndex++;priorJump=leap.jump;
                        if(player.grounded&&player.X>3900)break;
                    }
                    routeWaypoint=30;continue;
                }
                if(id=="J-8-4"&&location==3&&player.grounded&&player.Y==48&&player.X>=4528&&player.X<4576){
                    var release=new Controls{horizontal=1,run=true};Step(release);inputs.Add(release);frameIndex++;priorJump=false;
                    for(int tick=0;tick<60&&phase==GamePhase.Playing;tick++){
                        var leap=new Controls{horizontal=1,run=true,jump=tick<22,jumpPressed=tick==0};
                        Step(leap);inputs.Add(leap);frameIndex++;priorJump=leap.jump;
                        if(player.grounded&&player.X>4610)break;
                    }
                    routeWaypoint=40;continue;
                }
                Vector2 aim=RouteTarget();
                if(id=="J-8-4"&&location==0&&routeWaypoint==1&&player.grounded){
                    var plant=actors.First(a=>a.data.type=="Piranha"&&a.x==760);
                    int cycle=plant.age%140;
                    if(cycle<90||cycle>100){Step(default);inputs.Add(default);frameIndex++;priorJump=false;continue;}
                    routeWaypoint=2;
                }
                float startX=player.X;int startMaze=mazeCorrect,startHidden=actors.Count(a=>a.data.hidden&&a.data.type=="Block");bool startPassed=sectionPassed;
                var actions=new List<RouteAction>();
                foreach(bool run in new[]{true,false}){
                    actions.Add(new RouteAction{horizontal=1,run=run});
                    foreach(int hold in new[]{8,22,38})foreach(int delay in new[]{0,1})actions.Add(new RouteAction{horizontal=1,run=run,hold=hold,delay=delay});
                    actions.Add(new RouteAction{horizontal=1,run=run,delay=6,hold=28});
                }
                actions.Add(new RouteAction{horizontal=0,hold=0});actions.Add(new RouteAction{horizontal=0,hold=28});
                foreach(bool run in new[]{true,false})foreach(int hold in new[]{0,12,28})actions.Add(new RouteAction{horizontal=-1,hold=hold,run=run});
                foreach(int back in new[]{12,18,30})foreach(int runup in new[]{4,16,24})actions.Add(new RouteAction{horizontal=1,backup=back,delay=back+runup,hold=38,run=true});
                if(id=="J-8-4"&&location==2)
                    foreach(int pauseFrames in new[]{12,24,36,48})foreach(int hold in new[]{22,38})
                        actions.Add(new RouteAction{horizontal=1,run=true,pause=pauseFrames,delay=pauseFrames+1,hold=hold});
                if(id=="J-8-4"&&location==5)
                    foreach(int turn in new[]{8,16,24,32})actions.Add(new RouteAction{horizontal=-1,turn=turn});
                if(Math.Abs(player.X-aim.x)<80&&(id=="8-4"&&location<5||id=="J-8-4"&&(location==0||location==5))){
                    foreach(int h in new[]{-1,0,1})actions.Add(new RouteAction{horizontal=h,down=true});
                }
                if(area.underwater){
                    actions.Clear();
                    foreach(int h in new[]{-1,0,1}){
                        foreach(int hold in new[]{0,8,18,38})actions.Add(new RouteAction{horizontal=h,hold=hold});
                        actions.Add(new RouteAction{horizontal=h,delay=1,hold=5,repeat=12});
                        actions.Add(new RouteAction{horizontal=h,delay=1,hold=3,repeat=8});
                    }
                }
                var snapshot=new RouteSnapshot(this);var savedTrace=trace;trace=null;
                float best=float.NegativeInfinity;int bestSteps=12;RouteAction winner=default;
                foreach(var action in actions){
                    snapshot.Restore();
                    // Static masonry beyond an 84-frame movement envelope
                    // cannot collide in this trial. Restore the complete actor
                    // list before committing inputs and during fresh replay.
                    actors.RemoveAll(a=>(a.data.type=="Stone"||a.data.type=="JTile"||a.data.type=="Floor")&&(a.x+a.w<startX-256||a.x>startX+320));
                    bool jump=priorJump,airborne=!player.grounded;float scoreValue=0;int simulated=0;
                    for(int f=0;f<84;f++){
                        var c=RouteInput(action,f,jump);Step(c);jump=c.jump;simulated++;
                        if(inTransport||phase!=GamePhase.Playing||player.Y<-40)break;
                        airborne|=!player.grounded;
                        if(airborne&&player.grounded)break;
                    }
                    if(phase==GamePhase.Dying||player.Y<-40)scoreValue=-100000+simulated;
                    else if(phase==GamePhase.Castle||phase==GamePhase.Clear||phase==GamePhase.Victory)scoreValue=1000000;
                    else if(inTransport)scoreValue=500000;
                    else{
                        float dx=aim.x-player.X;
                        scoreValue=(player.X-startX)*3;
                        if((level.id=="4-4"&&routeWaypoint<3)||level.id=="J-4-4"||(level.id=="J-7-4"&&routeWaypoint<3)||(level.id=="J-6-4"&&routeWaypoint<2)||level.id.EndsWith("8-4")&&!(level.id=="8-4"&&location==5)&&!(level.id=="J-8-4"&&location==3&&routeWaypoint>=40))
                            scoreValue=(Math.Abs(aim.x-startX)-Math.Abs(dx))*3;
                        if(Math.Abs(dx)<240)scoreValue-=Math.Abs(player.Y-aim.y)*(Math.Abs(dx)<64?3f:1f);
                        else if(aim.y>player.Y+32&&dx<500)scoreValue-=Math.Abs(player.Y-aim.y)*.7f;
                        if(player.grounded)scoreValue+=7;
                        scoreValue+=(startHidden-actors.Count(a=>a.data.hidden&&a.data.type=="Block"))*500;
                        if(player.Y<0)scoreValue-=100;
                        if(player.X<startX-50&&aim.x>=startX)scoreValue-=10000;
                        if(mazeCorrect>startMaze)scoreValue+=5000;
                        if(!startPassed&&sectionPassed)scoreValue+=5000;
                        if(player.X>aim.x+32&&Math.Abs(player.Y-aim.y)>28&&aim.x>startX)scoreValue-=1500;
                    }
                    if(scoreValue>best){best=scoreValue;winner=action;bestSteps=simulated;}
                }
                snapshot.Restore();trace=savedTrace;
                if(best<-90000){result.reason="all lookahead branches die";break;}
                int commit=Math.Min(bestSteps,Math.Abs(aim.x-player.X)<40?3:12);
                for(int f=0;f<commit&&phase==GamePhase.Playing&&!inTransport;f++){
                    var c=RouteInput(winner,f,priorJump);Step(c);priorJump=c.jump;inputs.Add(c);frameIndex++;
                }
                if(location==lastLocation&&Math.Abs(player.X-lastX)<2)stall++;else stall=0;
                lastLocation=location;lastX=player.X;
                if(stall>25){result.reason="no progress";break;}
                if(frameIndex%180<12){Debug.Log($"CASTLE_ROUTE_PROGRESS {id} frames={frameIndex} loc={location} x={player.X:F1} y={player.Y:F1} aim={aim} score={best:F1}");}
            }
            result.frames=inputs.Count;result.location=location;result.x=player.X;result.y=player.Y;result.phase=phase.ToString();
            trace=null;frame=0;NewGame(id);foreach(var input in inputs)Step(input);
            if(!result.pass&&(location!=result.location||Math.Abs(player.X-result.x)>1||Math.Abs(player.Y-result.y)>1))
                result.reason+=$"; planning/replay mismatch: {location} {player.X} {player.Y}";
            if(result.pass){
                result.pass=phase==GamePhase.Castle||phase==GamePhase.Clear||phase==GamePhase.Victory;
                result.reason=result.pass?"input-only replay reached castle axe":$"replay mismatch {phase} x={player.X} y={player.Y}";
                if(result.pass){

                    for(int wait=0;wait<1800&&level.id==id&&phase!=GamePhase.Victory;wait++)Step(default);
                    string next=(id.StartsWith("J-")?"J-":"")+(int.Parse(id[id.Length-3].ToString())+1)+"-1";
                    bool final=id.EndsWith("8-4");
                    result.pass=final?phase==GamePhase.Victory:level.id==next&&phase==GamePhase.Playing;
                    result.events.Add("Exit: "+level.id+" "+phase);
                    result.reason=result.pass?"input-only replay and castle exit passed":"castle exit did not advance";
                }
            }

            File.WriteAllText(Path.Combine(output,id+".json"),JsonUtility.ToJson(result,true));
            File.WriteAllLines(Path.Combine(output,id+"-inputs.txt"),inputs.Select(c=>$"{c.horizontal},{(c.run?1:0)},{(c.jump?1:0)},{(c.jumpPressed?1:0)},{(c.down?1:0)}"));
            trace=null;Debug.Log("CASTLE_ROUTE_RESULT "+JsonUtility.ToJson(result));return result;
        }
    }
}
#endif
