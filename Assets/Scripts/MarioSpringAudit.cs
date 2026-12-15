using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Mario
{
    public sealed partial class MarioGame
    {
        Actor SpringFixture(bool actual=false)
        {
            Actor spring;
            if(actual)
            {
                NewGame("2-1");spring=actors.First(a=>a.data.type=="Springboard");
                foreach(var a in actors)if(a.IsEnemy)a.alive=false;
            }
            else
            {
                AuditArena();spring=Spawn(new NodeData{type="Springboard",group="Solid",x=160,y=29,width=16,height=29});
            }
            spring.active=true;cameraX=spring.x-96;player.X=spring.x+2;player.Y=spring.Top+1;
            player.grounded=false;player.vx4096=0;player.vy256=-512;
            player.jumpCut=true;player.jumpOrigin=player.y256+100*256;standing=null;ClearJumpAssist();
            return spring;
        }
        public void RunSpringAudit(Action<string,bool,string> record)
        {
            bool original=responsiveControls;
            void Check(string n,bool p,string d="")=>record("Springs: "+n,p,d);
            try
            {
                foreach(bool legacy in new[]{false,true})
                foreach(bool boost in new[]{false,true})
                {
                    responsiveControls=!legacy;var spring=SpringFixture();float top=spring.Top,baseY=spring.y,peak=top,min=spring.h;
                    bool baseFixed=true,restored=false;int firstLaunch=-1;var poses=new HashSet<string>();
                    for(int i=0;i<70;i++)
                    {
                        Step(new Controls{jump=boost,jumpPressed=boost&&i==0});
                        if(firstLaunch<0&&player.vy256>0&&!player.grounded)firstLaunch=i;
                        if(firstLaunch>=0&&Mathf.Abs(spring.h-spring.data.height)<.01f)restored=true;
                        peak=Mathf.Max(peak,player.Y);min=Mathf.Min(min,spring.h);baseFixed&=Mathf.Abs(spring.y-baseY)<.01f;
                        if(i<18){RefreshVisuals();poses.Add(spring.visual.CurrentSignature);}
                    }
                    string label="legacy="+legacy+" boost="+boost;
                    Check("compresses and restores "+label,min<spring.data.height-6&&restored,"min="+min+" restored="+restored);
                    Check("rendered poses change "+label,poses.Count>=3,"poses="+poses.Count);
                    Check("base stays fixed "+label,baseFixed);
                    Check("launch follows compression "+label,firstLaunch>=6&&firstLaunch<=20,"tick="+firstLaunch);
                    Check("bounce has useful height after falling "+label,peak-top>(boost?150:45),"rise="+(peak-top));
                    Check("bounce clears jump assistance "+label,jumpBufferTicks==0);
                }
                // The wall next to the actual 2-1 spring is 160px tall. Verify a
                // complete playable arc rather than just checking positive velocity.
                responsiveControls=true;var real=SpringFixture(true);float wallX=real.x+32,wallTop=160;bool landed=false,crossing=false;
                for(int i=0;i<160;i++)
                {
                    crossing|=player.Y>wallTop+4;
                    int dir=crossing&&player.X<wallX+5?1:0;
                    Step(new Controls{jump=true,jumpPressed=i==0,horizontal=dir});
                    if(player.grounded&&player.X>=wallX&&Mathf.Abs(player.Y-wallTop)<.1f){landed=true;break;}
                }
                Check("2-1 spring clears adjacent 160px wall",landed,"player="+player.X+","+player.Y);
                foreach(int direction in new[]{-1,1})
                {
                    var spring=SpringFixture();float lastX=player.X;bool movesForward=true;
                    for(int i=0;i<12;i++)
                    {
                        Step(new Controls{horizontal=direction,run=true,jump=true,jumpPressed=i==0});
                        movesForward&=(player.X-lastX)*direction>=0;lastX=player.X;
                    }
                    Check("direction input during compression does not push rider sideways "+direction,
                        movesForward&&player.VY>10&&springRider==null,"x="+player.X+" vy="+player.VY);
                }
                foreach(int powerLevel in new[]{1,2,3})
                {
                    var spring=SpringFixture();power=powerLevel;float peak=player.Y;bool launchCleared=false;
                    for(int i=0;i<48;i++)
                    {
                        // Tap midway through compression; releasing must not lose the boost.
                        Step(new Controls{jumpPressed=i==5,jump=i==5});peak=Mathf.Max(peak,player.Y);
                        if(player.VY>10)launchCleared=springRider==null&&standing==null&&jumpBufferTicks==0&&coyoteTicks==0;
                    }
                    Check("compression tap boosts every player form "+powerLevel,peak-spring.data.y>150&&launchCleared,"peak="+peak);
                }
                {
                    var spring=SpringFixture();Step(default);player.X=spring.x+spring.w+8;
                    for(int i=0;i<20;i++)Step(default);
                    Check("leaving compressed spring cancels remote launch",springRider==null&&player.VY<=0&&Mathf.Abs(spring.h-spring.data.height)<.01f);
                }
                {
                    var spring=SpringFixture();Step(default);int state=spring.springFrame;float y=player.Y;
                    PauseGame();for(int i=0;i<20;i++)Step(default);
                    Check("pause freezes spring and rider",spring.springFrame==state&&player.Y==y);
                    ResumeGame();for(int i=0;i<12&&player.vy256<=0;i++)Step(default);
                    Check("resume completes spring launch",player.VY>4&&springRider==null);
                }
                foreach(string transition in new[]{"death","load","pipe"})
                {
                    var spring=SpringFixture();Step(default);
                    if(transition=="death")Die();
                    else if(transition=="load")LoadLocation(0);
                    else BeginTransport(new Actor{data=new NodeData{targetLocation=0}},Vector2.down);
                    Check("transition clears spring rider "+transition,springRider==null&&spring.springFrame==0&&Mathf.Abs(spring.h-spring.data.height)<.01f);
                }
                {
                    var spring=SpringFixture();Spawn(new NodeData{type="Stone",group="Solid",x=144,y=80,width=64,height=16});
                    float peak=player.Y;for(int i=0;i<30;i++){Step(new Controls{jump=true,jumpPressed=i==0});peak=Mathf.Max(peak,player.Y);}
                    Check("boost still respects solid ceiling",peak<=48.01f,"peak="+peak);
                }
            }
            finally{responsiveControls=original;NewGame("1-1");}
        }
        public void RunJapaneseSpringAudit(Action<string,bool,string> record)
        {
            bool original=responsiveControls;
            try
            {
                responsiveControls=true;
                foreach(string id in new[]{"J-2-1","J-3-1","J-4-1","J-7-3","J-8-2"})
                foreach(bool boost in new[]{false,true})
                {
                    NewGame(id);invulnerable=10000;
                    var spring=actors.First(a=>a.data.type=="Springboard");
                    cameraX=Mathf.Max(0,spring.x-96);player.X=spring.x+2;player.Y=spring.Top+1;
                    player.grounded=false;player.vx4096=0;player.vy256=-512;standing=null;ClearJumpAssist();
                    for(int tick=0;tick<25&&player.VY<=0;tick++)Step(new Controls{jump=boost});
                    float expected=boost?(id=="J-4-1"||id=="J-8-2"?12:32):7;
                    record("Japanese springs: actual spring force "+id+" boosted="+boost,
                        player.VY>expected-1&&player.VY<=expected,"vy="+player.VY);
                }
                foreach(int form in new[]{1,2,3})
                {
                    NewGame("J-7-3");power=form;
                    bool jumped=false,launched=false,landed=false;float peak=player.Y;
                    for(int tick=0;tick<700&&phase==GamePhase.Playing;tick++)
                    {
                        bool jumpNow=!jumped&&player.X>=230;
                        if(jumpNow)jumped=true;
                        int direction=player.X<(launched?738:330)?1:0;
                        Step(new Controls{horizontal=direction,run=true,jump=jumped,jumpPressed=jumpNow});
                        launched|=player.VY>6;
                        peak=Mathf.Max(peak,player.Y);
                        if(player.grounded&&player.X>=720&&player.X<784&&Mathf.Abs(player.Y-128)<.1f)
                        {landed=true;break;}
                    }
                    record("Japanese springs: J-7-3 start to first high ledge form="+form,
                        landed,"x="+player.X+" y="+player.Y+" peak="+peak+" phase="+phase);
                }
            }
            finally{responsiveControls=original;NewGame("1-1");}
        }
        public void RunWindAudit(Action<string,bool,string> record)
        {
            bool original=responsiveControls;int count=0;
            try
            {
                responsiveControls=true;
                foreach(var course in Levels.Where(l=>l.Japanese&&new[]{2,3,7}.Contains(l.World)))
                for(int ai=0;ai<course.areas.Length;ai++)
                foreach(var source in course.areas[ai].nodes.Where(n=>n.type=="Springboard"))
                foreach(int form in new[]{1,2,3})
                {
                    count++;power=form;LoadLevel(course.id,Array.FindIndex(course.locations,l=>l.area==ai));invulnerable=10000;
                    var spring=actors.First(a=>a.data.type=="Springboard"&&a.x==source.x&&a.data.y==source.y);
                    foreach(var enemy in actors.Where(a=>a.IsEnemy))enemy.alive=false;
                    cameraX=Mathf.Max(0,spring.x-96);player.X=spring.x+2;player.Y=spring.Top+1;
                    player.grounded=false;player.vx4096=0;player.vy256=-512;standing=null;ClearJumpAssist();
                    for(int f=0;f<25&&player.VY<=0;f++)Step(new Controls{jump=true});
                    bool launched=player.VY>31;
                    for(int f=0;f<48;f++)Step(new Controls{horizontal=1,run=true});
                    for(int f=0;f<12;f++)Step(new Controls{run=true});
                    float stoppedX=player.X,maxStep=0;
                    for(int f=0;f<400&&phase==GamePhase.Playing&&!player.grounded;f++)
                    {float oldX=player.X;Step(new Controls{run=true});maxStep=Mathf.Max(maxStep,Mathf.Abs(player.X-oldX));}
                    float drift=player.X-stoppedX;
                    string label=course.id+" x="+source.x+" form="+form;
                    record("Wind: spring release retains only environmental drift "+label,
                        launched&&player.vx4096==0&&maxStep<=1&&(course.id=="J-7-3"?drift>0:drift==0),
                        "drift="+drift+" vx="+player.VX+" maxStep="+maxStep);
                }
                record("Wind: all green springs and forms",count==39,"cases="+count);
                foreach(bool responsive in new[]{false,true})foreach(int form in new[]{1,2,3})
                {
                    responsiveControls=responsive;NewGame("J-7-3");power=form;invulnerable=10000;
                    player.X=738;player.Y=128;player.vx4096=player.vy256=0;player.grounded=true;cameraX=626;
                    standing=null;ClearJumpAssist();
                    int pushes=0;
                    for(int f=0;f<16;f++)
                    {int next=frame+1;if((next&((next&128)!=0?1:3))==0)pushes++;Step(new Controls{run=true});}
                    string label="form="+form+" responsive="+responsive;
                    record("Wind: neutral input retains original push cadence "+label,
                        phase==GamePhase.Playing&&player.grounded&&player.X==738+pushes&&player.Y==128,
                        "x="+player.X+" expected="+(738+pushes));
                    float before=player.X;
                    for(int f=0;f<18;f++)Step(new Controls{horizontal=-1,run=true});
                    record("Wind: player can counter-steer "+label,player.X<before&&player.vx4096<0,"x="+player.X);
                }
                foreach(var course in Levels)
                for(int ai=0;ai<course.areas.Length;ai++)
                foreach(var wind in course.areas[ai].nodes.Where(n=>n.type=="Wind"))
                {
                    NewGame(course.id);LoadLocation(Array.FindIndex(course.locations,l=>l.area==ai));
                    player.X=wind.x+32;player.Y=128;cameraX=player.X-96;RefreshVisuals();
                    string label=course.id+"/"+ai;
                    record("Wind: every zone has visible leaves "+label,windLeaves!=null&&windLeaves.Length==12&&
                        windLeaves.All(r=>r.enabled&&r.sprite!=null&&r.sprite.rect.width==8),"");
                    var positions=windLeaves.Select(r=>r.transform.localPosition).ToArray();
                    areaFrame+=8;RefreshVisuals();
                    record("Wind: leaves animate "+label,windLeaves.Where((r,i)=>r.transform.localPosition!=positions[i]).Count()==12,"");
                    positions=windLeaves.Select(r=>r.transform.localPosition).ToArray();
                    PauseGame();for(int f=0;f<8;f++){Step(default);RefreshVisuals();}
                    record("Wind: pause freezes leaves "+label,windLeaves.Where((r,i)=>r.transform.localPosition==positions[i]).Count()==12,"");
                    ResumeGame();player.X=wind.x-20;RefreshVisuals();
                    record("Wind: leaving zone hides leaves "+label,windLeaves.All(r=>!r.enabled),"");
                    var oldLeaves=windLeaves;LoadLocation(location);
                    record("Wind: reload releases previous visual pool "+label,oldLeaves.All(r=>r==null)&&windLeaves==null,"");
                }
                NewGame("1-1");RefreshVisuals();
                record("Wind: calm level has no leaves",windLeaves==null,"");
            }
            finally{responsiveControls=original;NewGame("1-1");}
        }
        public void RunAllSpringAudit(Action<string,bool,string> record)
        {
            bool original=responsiveControls;int springs=0,cases=0,greenCount=0;
            try
            {
                foreach(var course in Levels)
                for(int ai=0;ai<course.areas.Length;ai++)
                foreach(var source in course.areas[ai].nodes.Where(n=>n.type=="Springboard"))
                {
                    springs++;
                    bool expectedGreen=course.Japanese&&new[]{2,3,7}.Contains(course.World);
                    if(expectedGreen)greenCount++;
                    int entry=Array.FindIndex(course.locations,l=>l.area==ai);
                    string label=course.id+" area="+ai+" x="+source.x;
                    record("All springs: reachable area "+label,entry>=0,"");
                    if(entry<0)continue;
                    foreach(bool responsive in new[]{false,true})
                    foreach(int form in new[]{1,2,3})
                    foreach(int mode in new[]{0,1,2}) // ordinary, held A, brief compression tap
                    {
                        cases++;responsiveControls=responsive;power=form;LoadLevel(course.id,entry);invulnerable=10000;
                        var spring=actors.First(a=>a.data.type=="Springboard"&&a.x==source.x&&a.data.y==source.y);
                        cameraX=Mathf.Max(0,spring.x-96);player.X=spring.x+2;player.Y=spring.Top+1;
                        player.grounded=false;player.vx4096=0;player.vy256=-512;standing=null;ClearJumpAssist();
                        float bottom=spring.y,min=spring.h;bool fixedBase=true,compressed=false;int launch=-1;
                        bool visualCase=responsive&&form==1&&mode==1;
                        var poses=new HashSet<string>();bool artCorrect=true,boundsCorrect=true;
                        for(int tick=0;tick<25;tick++)
                        {
                            Step(new Controls{jump=mode==1||(mode==2&&tick==5),jumpPressed=mode==2&&tick==5});
                            min=Mathf.Min(min,spring.h);fixedBase&=Mathf.Abs(spring.y-bottom)<.01f;
                            compressed|=springRider==spring;
                            if(visualCase)
                            {
                                RefreshVisuals();poses.Add(spring.visual.CurrentSignature);
                                artCorrect&=spring.visual.CurrentSignature.Contains(" green/")==expectedGreen;
                                var top=spring.visual.GetComponentsInChildren<SpriteRenderer>().First(r=>r.sprite.name.EndsWith(expectedGreen?"spring-green-top":course.areas[ai].setting.Contains("Alt2")?"0906":"0909"));
                                boundsCorrect&=Mathf.Abs(top.bounds.max.y-spring.Top)<.01f;
                            }
                            if(player.VY>0&&!player.grounded){launch=tick;break;}
                        }
                        string scenario=label+" form="+form+" mode="+mode+" responsive="+responsive;
                        float expected=mode==0?7:expectedGreen?32:12;
                        record("All springs: force "+scenario,launch>=0&&player.VY>expected-1&&player.VY<=expected,"vy="+player.VY);
                        record("All springs: compression and reset "+scenario,compressed&&fixedBase&&min<=source.height-8&&springRider==null&&Mathf.Abs(spring.h-source.height)<.01f,"min="+min+" launch="+launch);
                        record("All springs: launch clears terrain "+scenario,phase==GamePhase.Playing&&!SolidOverlaps(PlayerBounds),"at="+player.X+","+player.Y);
                        if(visualCase)record("All springs: palette and animated contact surface "+label,
                            artCorrect&&boundsCorrect&&poses.Count>=3,"green="+expectedGreen+" poses="+poses.Count+" bounds="+boundsCorrect);
                    }
                }
                record("All springs: complete catalog",springs==27&&cases==486&&greenCount==13,"springs="+springs+" cases="+cases+" green="+greenCount);
            }
            finally{responsiveControls=original;NewGame("1-1");}
        }
        IEnumerator SpringSmoke(string output)
        {
            int before=smokeErrors,count=0;var checks=new List<string>();
            RunSpringAudit((n,p,d)=>{count++;checks.Add((p?"PASS ":"FAIL ")+n+" "+d);SmokeCheck(p,n+" "+d);});
            var spring=SpringFixture(true);var trace=new List<string>{"tick,playerY,vy,springHeight,grounded"};
            for(int i=0;i<50;i++)
            {
                Step(new Controls{jump=true,jumpPressed=i==0});
                trace.Add(FormattableString.Invariant($"{i},{player.Y},{player.VY},{spring.h},{player.grounded}"));
                if(i==0||i==5||i==11||i==30)
                {RefreshVisuals();yield return null;yield return new WaitForEndOfFrame();SaveScreen(output,"spring-"+i);}
            }
            string result="MARIO_SPRING_"+(smokeErrors==before?"PASS":"FAIL")+" checks="+count+" errors="+(smokeErrors-before);
            File.WriteAllLines(Path.Combine(output,"spring-checks.txt"),checks);File.WriteAllLines(Path.Combine(output,"spring-trace.csv"),trace);
            File.WriteAllText(Path.Combine(output,"spring-result.txt"),result);Debug.Log(result);NewGame("1-1");
        }
    }
}
