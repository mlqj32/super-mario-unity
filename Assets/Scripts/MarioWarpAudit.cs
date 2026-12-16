using System;
using System.Linq;
using UnityEngine;

namespace Mario
{
    public sealed partial class MarioGame
    {
        public void RunWaterPipeAudit(Action<string,bool,string> check)
        {
            int entrances=0,cases=0;
            foreach(var course in Levels)
            for(int ai=0;ai<course.areas.Length;ai++)
            {
                var water=course.areas[ai];if(!water.underwater)continue;
                int entry=Array.FindIndex(course.locations,l=>l.area==ai);
                foreach(var pipe in water.nodes.Where(n=>n.type=="PipeHorizontal"||n.type=="PipeSideEntry"))
                {
                    entrances++;
                    bool valid=pipe.targetLocation>=0||!string.IsNullOrEmpty(pipe.targetMap);
                    check("Water pipes: "+course.id+" area="+ai+" x="+pipe.x+" has destination",valid,"");
                    if(!valid)continue;
                    foreach(int form in new[]{1,2,3})foreach(int approach in new[]{0,1,2})
                    {
                        cases++;power=form;LoadLevel(course.id,entry);invulnerable=10000;
                        var actor=actors.First(a=>a.data.type==pipe.type&&a.x==pipe.x&&a.data.y==pipe.y);
                        player.X=actor.x-48;player.Y=actor.y+24;player.vx4096=ClassicMotor.WalkSpeed;player.vy256=0;player.grounded=false;
                        cameraX=Math.Max(0,player.X-96);standing=null;ClearJumpAssist();
                        bool arrived=false;string expected=string.IsNullOrEmpty(pipe.targetMap)?course.id:pipe.targetMap;
                        int destination=Math.Max(0,pipe.targetLocation);
                        trace=s=>{if(s=="Location "+expected+"/"+destination)arrived=true;};
                        for(int tick=0;tick<240&&!arrived&&phase==GamePhase.Playing;tick++)
                        {
                            bool paddle=approach==1&&player.Y<actor.y+8&&player.VY<=0;
                            Step(new Controls{horizontal=1,jump=paddle,jumpPressed=paddle,down=approach==2});
                        }
                        trace=null;
                        check("Water pipes: "+course.id+" area="+ai+" x="+pipe.x+" form="+form+" approach="+approach,
                            arrived&&power==form&&phase==GamePhase.Playing,"at="+player.X+","+player.Y+" power="+power+" crouched="+player.crouched+" phase="+phase);
                    }
                }
            }
            check("Water pipes: complete underwater exit catalog",entrances==11&&cases==99,"entrances="+entrances+" cases="+cases);
            NewGame("1-1");
        }
        public void RunPassageAudit(Action<string,bool,string> check)
        {
            int passages=0,exits=0;
            foreach(var course in Levels)
            for(int ai=0;ai<course.areas.Length;ai++)
            {
                var sourceArea=course.areas[ai];
                int entry=Array.FindIndex(course.locations,l=>l.area==ai);
                if(entry<0){Debug.Log("PASSAGE_UNUSED_AREA "+course.id+"/"+ai+" exit="+sourceArea.exit);continue;}
                foreach(var source in sourceArea.nodes.Where(n=>n.contents=="Vine"||n.type=="PipeHorizontal"||n.type=="PipeSideEntry"||
                    (n.type.StartsWith("Pipe")&&(n.targetLocation>=0||!string.IsNullOrEmpty(n.targetMap)))))
                foreach(int size in new[]{1,2,3})
                {
                    string name=course.id+" area="+ai+" "+source.type+" x="+source.x+" size="+size;
                    if(source.type=="PipeEntry"&&sourceArea.nodes.Any(n=>n.group=="Solid"&&n.x==source.x&&n.y==source.y+16&&n.spriteOverride!=null&&n.spriteOverride.EndsWith("/14")))
                    {if(size==1)check(name+" downward-facing outlet is not a top entrance",true,"");continue;}
                    // Shared Japanese maps retain objects before a late entry.
                    // The one-way screen makes these unused copies inaccessible.
                    float earliest=course.locations.Where(l=>l.area==ai).Min(l=>l.x);
                    if(source.x+source.width<earliest-64&&source.targetLocation<0&&string.IsNullOrEmpty(source.targetMap))
                    {check(name+" unused shared-map vine is before every entry",true,"earliest="+earliest);continue;}
                    passages++;
                    bool valid=source.targetLocation>=0||!string.IsNullOrEmpty(source.targetMap);
                    check(name+" has destination",valid,source.targetMap+"/"+source.targetLocation);
                    if(!valid)continue;
                    string expectedMap=string.IsNullOrEmpty(source.targetMap)?course.id:source.targetMap;
                    int expectedLocation=Math.Max(0,source.targetLocation);
                    var destination=Levels.FirstOrDefault(l=>l.id==expectedMap);
                    if(destination==null||expectedLocation>=destination.locations.Length)
                    {check(name+" valid destination",false,expectedMap+"/"+expectedLocation);continue;}
                    power=size;LoadLevel(course.id,entry);invulnerable=10000;
                    var actor=actors.First(a=>a.data.type==source.type&&a.x==source.x&&a.data.y==source.y);
                    cameraX=Mathf.Max(0,source.x-96);bool arrived=false;
                    trace=s=>{if(s=="Location "+expectedMap+"/"+expectedLocation)arrived=true;};
                    if(source.contents=="Vine")
                    {
                        player.X=actor.x+2;player.Y=actor.y-PlayerHeight-.5f;player.vy256=768;player.grounded=false;
                        for(int f=0;f<3;f++)Step(new Controls{jump=true});
                        var vine=actors.FirstOrDefault(a=>a.data.type=="Vine");
                        check(name+" head bump grows vine",vine!=null,"");
                        if(vine!=null)
                        {
                            player.X=vine.x;player.Y=vine.y;player.vy256=0;
                            for(int f=0;f<180&&!arrived&&phase==GamePhase.Playing;f++)Step(new Controls{up=true});
                        }
                    }
                    else
                    {
                        bool side=source.type=="PipeHorizontal"||source.type=="PipeSideEntry";
                        player.X=side?actor.x-12:actor.x+actor.w/2-6;
                        player.Y=side?actor.y:actor.Top;player.grounded=true;player.vx4096=player.vy256=0;
                        for(int f=0;f<90&&!arrived&&phase==GamePhase.Playing;f++)
                            Step(new Controls{horizontal=side?1:0,down=!side});
                    }
                    trace=null;
                    check(name+" input reaches destination",arrived,"actual="+level.id+"/"+location+" x="+player.X+" y="+player.Y+" phase="+phase);
                    if(arrived)
                    {
                        // Falling entries may begin inside the ceiling tiles.
                        // They must actually clear it, survive, and remain controllable.
                        invulnerable=10000;
                        for(int f=0;f<45&&phase==GamePhase.Playing&&SolidOverlaps(PlayerBounds);f++)Step(default);
                        check(name+" arrival clears terrain and stays alive",phase==GamePhase.Playing&&!SolidOverlaps(PlayerBounds),"at="+player.X+","+player.Y+" phase="+phase+" destination="+level.id+"/"+location+" solids="+string.Join(";",actors.Where(a=>a.alive&&a.Solid&&!a.data.hidden&&PlayerBounds.Overlaps(a.Bounds)).Select(a=>a.data.type+":"+a.x+","+a.y+","+a.w+","+a.h)));
                    }
                }
                if(sourceArea.exit>=0)
                {
                    exits++;LoadLevel(course.id,entry);player.X=40;player.Y=-70;player.vy256=-256;
                    bool arrived=false;trace=s=>{if(s=="Location "+course.id+"/"+sourceArea.exit)arrived=true;};
                    Step(default);trace=null;
                    check(course.id+" area="+ai+" sky drop returns to main route",arrived,"location="+location);
                    if(arrived)check(course.id+" sky return outside solid terrain",!SolidOverlaps(PlayerBounds),"at="+player.X+","+player.Y);
                }
            }
            Debug.Log("MARIO_PASSAGE_COVERAGE entrances="+passages+" skyExits="+exits);
        }
        public void RunPipeReturnAudit(Action<string,bool,string> check)
        {
            foreach(string id in new[]{"3-1","7-1","7-2"})
            foreach(int size in new[]{1,2,3})
            {
                int inside=id=="3-1"?3:id=="7-1"?2:1,back=id=="7-2"?2:1;
                NewGame(id);power=size;invulnerable=10000;
                var entryPipe=actors.Single(a=>a.data.type.StartsWith("Pipe")&&a.data.targetLocation==inside);
                bool side=entryPipe.data.type=="PipeHorizontal";
                player.X=side?entryPipe.x-36:entryPipe.x+entryPipe.w/2-6;
                player.Y=side?entryPipe.y:entryPipe.Top;player.grounded=true;
                player.vx4096=player.vy256=0;cameraX=Mathf.Max(0,player.X-96);ClearJumpAssist();
                for(int f=0;f<140&&location!=inside&&phase==GamePhase.Playing;f++)
                    Step(new Controls{horizontal=side?1:0,down=!side});
                string label="Pipe return: "+id+" size="+size;
                check(label+" enter room with input",location==inside&&power==size,"location="+location);
                if(location!=inside)continue;
                var exitPipe=actors.Single(a=>a.data.type=="PipeHorizontal");
                check(label+" room exit has return target",exitPipe.data.targetLocation==back&&exitPipe.data.entrance<0,"target="+exitPipe.data.targetLocation);
                // Dry rooms enter from above. Drop through the left opening
                // before walking under the coin-room arch; walking right at
                // spawn lands on top of 3-1's high brick enclosure instead.
                // Water traversal is covered separately from its exit approach.
                if(area.underwater){player.X=exitPipe.x-48;player.Y=exitPipe.y+24;cameraX=player.X-96;}
                else if(id=="3-1")
                {
                    for(int f=0;f<180&&player.Y>.01f&&phase==GamePhase.Playing;f++)
                        Step(new Controls{horizontal=player.X>28?-1:0});
                    check(label+" drop through room entrance",player.Y==0&&phase==GamePhase.Playing,"x="+player.X+" y="+player.Y);
                }
                player.vx4096=player.vy256=0;standing=null;ClearJumpAssist();
                for(int f=0;f<500&&location==inside&&phase==GamePhase.Playing;f++)Step(new Controls{horizontal=1});
                check(label+" exit returns to main route",location==back&&phase==GamePhase.Playing&&power==size,
                    "location="+location+" x="+player.X+" y="+player.Y);
                if(location==back)
                {
                    var outlet=actors.Single(a=>a.data.entrance==back);
                    check(label+" emerge at correct pipe",Mathf.Abs(player.X-outlet.x-10)<.1f&&Mathf.Abs(player.Y-outlet.Top)<.1f&&!SolidOverlaps(PlayerBounds),"");
                    float x=player.X;
                    for(int f=0;f<20&&phase==GamePhase.Playing;f++)Step(new Controls{horizontal=1});
                    check(label+" continue after return",phase==GamePhase.Playing&&player.X>x+12&&!inTransport,"");
                }
            }
            NewGame("1-1");
        }
        public void RunWarpAudit(Action<string,bool,string> check)
        {
            foreach(int size in new[]{1,2,3})foreach(int world in new[]{8,7,6})
            {
                NewGame("4-2");LoadLocation(5);power=size;
                // Start on the final ledge. Walk off its right end, then return
                // below it to the selected pipe using normal movement only.
                player.X=784;player.Y=144;player.grounded=true;cameraX=672;
                for(int f=0;f<150&&player.X<972;f++)Step(new Controls{horizontal=1});
                for(int f=0;f<65;f++)Step(default);
                float goal=world==8?810:world==7?874:938;
                for(int f=0;f<500&&level.id=="4-2"&&phase==GamePhase.Playing;f++)
                {
                    bool hop=player.grounded&&player.X>goal+3;
                    Step(new Controls{horizontal=player.X>goal+1?-1:player.X<goal-1?1:0,
                        jump=hop||!player.grounded,jumpPressed=hop,down=Mathf.Abs(player.X-goal)<5});
                }
                check("4-2 ledge to W"+world+" size="+size,level.id==world+"-1",
                    "level="+level.id+" x="+player.X+" y="+player.Y+" camera="+cameraX+" phase="+phase);
            }
            foreach(var course in Levels.Where(l=>!l.Japanese))
            {
                LoadLevel(course.id);
                for(int i=0;i<course.locations.Length;i++)
                {
                    LoadLocation(i);
                    if(area.sections.Length==0)check(course.id+"/"+i+" scenery does not extend camera",areaWidth<=area.width,
                        "runtime="+areaWidth+" map="+area.width);
                }
            }
        }
    }
}
