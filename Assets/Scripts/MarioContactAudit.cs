using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Mario
{
    public sealed partial class MarioGame
    {
        Actor ContactFixture(int size=1,bool crouch=false)
        {
            // Private AreaData prevents the water fixture from changing the
            // shared 1-1 resource used by later fixtures and screenshots.
            EffectsArena();power=size;player.crouched=crouch;player.X=160;player.Y=64;
            player.grounded=false;player.vy256=512;
            var enemy=AuditActor("Goomba",160,64);enemy.vx=enemy.vy=0;return enemy;
        }
        bool ContactUnhurt(int size)=>phase==GamePhase.Playing&&power==size&&invulnerable==0;
        public void RunContactAudit(Action<string,bool,string> record)
        {
            void Check(string n,bool p,string d="")=>record("Contact: "+n,p,d);
            foreach(int size in new[]{1,2,3})
            foreach(bool crouch in new[]{false,true})
            foreach(int direction in new[]{-1,1})
            foreach(float overlap in new[]{.25f,2f,3.75f,4f,4.25f,8f})
            {
                var a=ContactFixture(size,crouch);
                player.X=direction<0?a.x-12+overlap:a.x+a.w-overlap;
                TickActor(a,default,player.Y-2);
                Check($"rising side size={size} crouch={crouch} side={direction} overlap={overlap}",
                    overlap<=4?ContactUnhurt(size):!ContactUnhurt(size),"phase="+phase+" power="+power);
            }
            foreach(int size in new[]{1,2,3})
            foreach(bool crouch in new[]{false,true})
            foreach(float overlap in new[]{.25f,2f,3.75f,4f,4.25f,8f})
            foreach(bool above in new[]{false,true})
            {
                var a=ContactFixture(size,crouch);
                player.Y=above?a.Top-overlap:a.y-PlayerHeight+overlap;
                TickActor(a,default,player.Y-2);
                Check($"rising vertical size={size} crouch={crouch} above={above} overlap={overlap}",
                    overlap<=4?ContactUnhurt(size):!ContactUnhurt(size),"phase="+phase+" power="+power);
                Check("rising contact never stomps",a.state<900);
            }
            foreach(int direction in new[]{-1,1})
            foreach(int size in new[]{1,2,3})
            foreach(string type in new[]{"Goomba","Koopa","Beetle","Shell","BeetleShell","BulletBill","HammerBro"})
            {
                ContactFixture(size);var a=AuditActor(type,160,64,type=="Koopa"||type=="HammerBro"?24:16);a.vx=a.vy=0;
                player.X=direction<0?a.x-11:a.x+a.w-1;player.Y=a.Top-1;player.vy256=-512;
                TickActor(a,default,a.Top+1);
                Check($"edge stomp remains generous {type} size={size} side={direction}",ContactUnhurt(size)&&player.VY>0&&score>0);
            }
            // Verify gameplay steps, not only direct collision calls.
            foreach(int direction in new[]{-1,1})
            {
                ContactFixture();var bill=AuditActor("BulletBill",160,64,14);bill.vx=0;
                player.X=direction<0?149:175;player.Y=60;player.vy256=1024;player.jumpOrigin=player.y256;
                bool hurt=false;for(int i=0;i<12;i++){Step(new Controls{jump=true});hurt|=phase!=GamePhase.Playing;}
                Check("jump glances along enemy edge "+direction,!hurt);
                ContactFixture();var enemy=actors[actors.Count-1];enemy.vx=0;player.X=direction<0?154:170;player.vy256=512;Step(new Controls{jump=true});
                Check("deep ascending side collision still hurts "+direction,phase==GamePhase.Dying&&enemy.state<900);
            }
            foreach(string type in new[]{"Spiny","SpinyEgg","Piranha","Bowser","Podoboo","Hammer","BowserFire","CastleFireball"})
            {
                ContactFixture();var a=AuditActor(type,160,64);a.vx=a.vy=0;a.age=100;
                if(type=="Piranha")a.originY=64;
                if(type=="CastleFireball"){a.originX=168;a.originY=72;a.state=0;}
                player.X=162;player.Y=65;player.vy256=-512;TickActor(a,default,96);
                Check(type+" deep hazard contact remains dangerous",phase==GamePhase.Dying&&a.state<900);
            }
            ContactFixture();area.underwater=true;var water=actors[actors.Count-1];player.Y=water.Top-1;player.vy256=-512;
            TickActor(water,default,water.Top+1);Check("water edge contact is forgiving but not a stomp",ContactUnhurt(1)&&water.state<900&&player.VY<0);
            player.Y=water.Top-8;TickActor(water,default,water.Top+1);Check("water deep contact hurts instead of stomping",phase==GamePhase.Dying&&water.state<900);
            ContactFixture();var starTarget=actors[actors.Count-1];star=300;player.X=149;TickActor(starTarget,default,62);
            Check("star keeps generous attack box",starTarget.state==1000&&phase==GamePhase.Playing);
            ContactFixture(2);var immune=actors[actors.Count-1];invulnerable=60;TickActor(immune,default,62);
            Check("existing damage invulnerability preserved",power==2&&phase==GamePhase.Playing);
            foreach(int direction in new[]{-1,1})
            foreach(float overlap in new[]{2f,3f,3.25f,6f})
            {
                ContactFixture();var flame=AuditActor("CastleFireball",160,64,8);flame.w=8;flame.originX=164;flame.originY=68;flame.state=0;
                player.X=direction<0?148+overlap:168-overlap;TickActor(flame,default,62);
                Check($"8px firebar keeps dangerous core side={direction} overlap={overlap}",overlap<=3?ContactUnhurt(1):phase==GamePhase.Dying);
            }
            foreach(string type in new[]{"Shell","BeetleShell"})
            foreach(int direction in new[]{-1,1})
            foreach(float overlap in new[]{2f,4f,6f})
            {
                ContactFixture();var shell=AuditActor(type,160,64);shell.vx=direction*3.5f;
                player.X=direction<0?shell.x+shell.vx-12+overlap:shell.x+shell.vx+shell.w-overlap;
                TickActor(shell,default,62);
                Check($"moving {type} side={direction} overlap={overlap}",overlap<=4?ContactUnhurt(1):phase==GamePhase.Dying);
            }
            ContactFixture();var coin=AuditActor("Coin",160,64);player.X=149;TickActor(coin,default,62);
            Check("coin pickup retains wider reach",coins==1&&!coin.alive);
            RunFlyingFishStompAudit(record);
            RunStompBounceAudit(record);
            RunContactSoundAudit(record);
            NewGame("1-1");
        }
        void RunFlyingFishStompAudit(Action<string,bool,string> record)
        {
            bool original=responsiveControls;
            try
            {
                foreach(int size in new[]{1,2,3})
                foreach(bool responsive in new[]{false,true})
                foreach(bool held in new[]{false,true})
                foreach(int direction in new[]{-1,1})
                foreach(int motion in new[]{0,1,2,3,4})
                {
                    EffectsArena();power=size;responsiveControls=responsive;
                    var fish=AuditActor("CheepCheep",160,64);fish.data.jumping=true;
                    fish.vx=direction*1.5f;fish.vy=motion<3?5.5f:motion==3?0:-1;
                    player.X=162;player.Y=fish.Top+.25f;player.vx4096=0;
                    player.vy256=motion==0?128:motion==1?0:-512;player.grounded=false;
                    player.jumpOrigin=player.y256;player.jumpCut=false;
                    Step(new Controls{jump=held});
                    string label=$"Flying fish: size={size} responsive={responsive} held={held} direction={direction} motion={motion}";
                    record(label+" feet contact",ContactUnhurt(size)&&fish.state==1000&&score==100&&player.vy256==(held?1024:768),
                        "phase="+phase+" fish="+fish.state+" vy="+player.vy256);
                    float start=player.Y;
                    for(int i=0;i<4;i++)Step(new Controls{jump=held});
                    record(label+" rebound continues",ContactUnhurt(size)&&player.Y>start+6&&score==100,"");
                }
                foreach(int size in new[]{1,2,3})
                foreach(string contact in new[]{"side","head","water","separating"})
                {
                    EffectsArena();power=size;
                    var fish=AuditActor("CheepCheep",160,64);fish.data.jumping=true;fish.vx=0;
                    fish.vy=contact=="separating"?-5:contact=="head"?0:5.5f;
                    player.X=162;player.Y=contact=="head"?fish.y-PlayerHeight+5:fish.Top+(contact=="side"?-10:contact=="separating"?-5:.25f);
                    player.vx4096=0;player.vy256=contact=="separating"?-128:128;player.grounded=false;
                    player.jumpOrigin=player.y256;player.jumpCut=false;
                    if(contact=="water")area.underwater=true;
                    Step(new Controls{jump=true});
                    record("Flying fish: "+contact+" size="+size,fish.state<900&&score==0&&
                        (contact=="separating"?ContactUnhurt(size):!ContactUnhurt(size)),"phase="+phase+" fish="+fish.state);
                }
            }
            finally{responsiveControls=original;NewGame("1-1");}
        }
        void RunStompBounceAudit(Action<string,bool,string> record)
        {
            bool original=responsiveControls;
            var originalTrace=trace;var contactSounds=new List<string>();
            trace=message=>{if(message.StartsWith("Sound "))contactSounds.Add(message.Substring(6));originalTrace?.Invoke(message);};
            string[] targets={"Goomba","Koopa","Beetle","Shell","BeetleShell","BulletBill","HammerBro",
                "Blooper","CheepCheep","Lakitu","jumping Koopa","floating Koopa","horizontal Koopa","moving Shell","moving BeetleShell"};
            try
            {
                foreach(string target in targets)
                foreach(int size in new[]{1,2,3})
                foreach(bool responsive in new[]{false,true})
                foreach(int holdTicks in new[]{0,4,90})
                {
                    EffectsArena();responsiveControls=responsive;power=size;
                    string type=target.Substring(target.LastIndexOf(' ')+1);
                    var enemy=AuditActor(type,160,64,type=="Koopa"||type=="HammerBro"?24:16);
                    enemy.data.jumping=target=="jumping Koopa";enemy.data.floating=target=="floating Koopa";
                    if(target=="horizontal Koopa")enemy.data.action="horizontal-flight";
                    enemy.vx=target.StartsWith("moving ")?3.5f:0;enemy.vy=0;
                    player.X=162;player.Y=enemy.Top+1;player.vx4096=0;player.vy256=-512;player.grounded=false;
                    // Reproduce a real descent: the preceding jump has already been cut.
                    // Both old origins and sprint/spring gravity must be irrelevant to the new bounce.
                    player.jumpCut=true;player.jumpOrigin=player.y256+(size==2?100:-100)*256;
                    player.jumpGravity=responsive?40:112;player.fallGravity=responsive?144:112;
                    contactSounds.Clear();Step(new Controls{jump=holdTicks>0});
                    string label=$"Stomp: {target} size={size} responsive={responsive} hold={holdTicks}";
                    string expectedSound=target=="Shell"||target=="BeetleShell"?"Kick":"Stomp";
                    record(label+" exactly one contact sound",contactSounds.Count==1&&contactSounds[0]==expectedSound,
                        "expected="+expectedSound+" actual="+string.Join(",",contactSounds));
                    bool winged=target.EndsWith(" Koopa");
                    bool transformed=winged?enemy.data.type=="Koopa"&&!enemy.data.jumping&&!enemy.data.floating&&enemy.data.action==null:
                        type=="Koopa"?enemy.data.type=="Shell":type=="Beetle"?enemy.data.type=="BeetleShell":
                        type=="Shell"||type=="BeetleShell"?Mathf.Abs(enemy.vx)==(target.StartsWith("moving ")?0:3.5f):enemy.state>=900;
                    record(label+" contact",phase==GamePhase.Playing&&power==size&&player.vy256>0&&
                        (target.StartsWith("moving ")?score==0:score>0)&&transformed,"");
                    float start=player.Y,peak=start;int ticks=0;
                    while(player.vy256>0&&ticks<90&&phase==GamePhase.Playing)
                    {Step(new Controls{horizontal=1,run=true,jump=ticks<holdTicks});peak=Mathf.Max(peak,player.Y);ticks++;}
                    float rise=peak-start;
                    bool height=holdTicks==90?rise>=50:holdTicks==4?rise>=20&&rise<45:rise>=8&&rise<20;
                    record(label+" full bounce arc",height&&phase==GamePhase.Playing&&power==size,"rise="+rise+" ticks="+ticks);
                    int falling=player.vy256;Step(new Controls{horizontal=1,run=true,jump=true,jumpPressed=true});
                    record(label+" no extra air jump",player.vy256<0&&player.vy256<=falling,"");
                    // Remove the tested target after the measured arc; isolate landing/rejump
                    // from another collision with its surviving shell or newly spawned attacks.
                    foreach(var a in actors)if(a.IsEnemy)a.alive=false;
                    for(int f=0;f<150&&!player.grounded&&phase==GamePhase.Playing;f++)Step(new Controls{horizontal=1,run=true});
                    bool landed=player.grounded;Step(new Controls{jump=true,jumpPressed=true});
                    record(label+" landing can jump again",landed&&phase==GamePhase.Playing&&player.vy256>0&&!player.grounded,"");
                }
                foreach(bool responsive in new[]{false,true})
                {
                    EffectsArena();responsiveControls=responsive;
                    var turtle=AuditActor("Koopa",160,64,24);turtle.data.floating=true;
                    player.X=162;player.Y=turtle.Top+1;player.vy256=-512;player.grounded=false;player.jumpCut=true;
                    int hits=0,previousScore=0;float start=player.Y,peak=start;bool highArcs=true;
                    for(int f=0;f<360&&hits<3&&phase==GamePhase.Playing;f++)
                    {
                        float delta=turtle.x+2-player.X;
                        Step(new Controls{horizontal=Mathf.Abs(delta)>1?Math.Sign(delta):0,jump=true});
                        peak=Mathf.Max(peak,player.Y);
                        if(score==previousScore)continue;
                        if(hits>0)highArcs&=peak-start>=50;
                        hits++;previousScore=score;start=peak=player.Y;
                    }
                    record("Stomp: continuous wing removal / shell / kick responsive="+responsive,
                        hits==3&&score==600&&phase==GamePhase.Playing&&power==1&&highArcs,
                        "hits="+hits+" score="+score+" highArcs="+highArcs);
                }
            }
            finally{trace=originalTrace;responsiveControls=original;NewGame("1-1");}
        }
        void RunContactSoundAudit(Action<string,bool,string> record)
        {
            var originalTrace=trace;bool original=responsiveControls;var emitted=new List<string>();
            trace=message=>{if(message.StartsWith("Sound "))emitted.Add(message.Substring(6));originalTrace?.Invoke(message);};
            void Check(string label,string expected)=>record("Contact audio: "+label,
                emitted.Count==1&&emitted[0]==expected,"expected="+expected+" actual="+string.Join(",",emitted));
            try
            {
                var stomp=Resources.Load<AudioClip>("Audio/Stomp");var kick=Resources.Load<AudioClip>("Audio/Kick");
                record("Contact audio: distinct playable assets",stomp!=null&&kick!=null&&stomp!=kick&&
                    stomp.length>.23f&&stomp.length<.26f&&kick.length>0,"");
                if(stomp!=null)
                {
                    var pcm=new float[stomp.samples*stomp.channels];bool loaded=stomp.GetData(pcm,0);float peak=0;
                    foreach(float sample in pcm)peak=Mathf.Max(peak,Mathf.Abs(sample));
                    record("Contact audio: audible bounded PCM",loaded&&peak>.25f&&peak<.35f,"peak="+peak);
                }
                foreach(string type in new[]{"Shell","BeetleShell"})
                foreach(int side in new[]{-1,1})
                {
                    EffectsArena();var shell=AuditActor(type,160,64);shell.vx=shell.vy=0;
                    player.X=side<0?150:170;player.Y=64;player.vy256=0;
                    emitted.Clear();TickActor(shell,default,64);Check(type+" side kick "+side,"Kick");
                }
                EffectsArena();var enemy=AuditActor("Goomba",160,64);enemy.vx=enemy.vy=0;
                player.X=162;player.Y=64;star=300;
                emitted.Clear();TickActor(enemy,default,64);Check("star defeat","Kick");
                emitted.Clear();Kill(enemy,true);
                record("Contact audio: dead enemy cannot repeat sound",emitted.Count==0,"");
                foreach(bool responsive in new[]{false,true})
                {
                    EffectsArena();responsiveControls=responsive;area.underwater=true;player.swimming=true;
                    player.X=160;player.Y=32;player.grounded=true;player.vy256=0;
                    emitted.Clear();Step(new Controls{jump=true,jumpPressed=true});
                    Check("swim shares original stomp sound responsive="+responsive,"Stomp");
                }
            }
            finally{trace=originalTrace;responsiveControls=original;NewGame("1-1");}
        }
        IEnumerator ContactSmoke(string output)
        {
            int before=smokeErrors,count=0;var checks=new List<string>();
            void Check(string n,bool p,string d=""){count++;checks.Add((p?"PASS ":"FAIL ")+n+" "+d);SmokeCheck(p,n+" "+d);}
            RunContactAudit(Check);
            var a=ContactFixture();player.X=150;player.Y=70;TickActor(a,default,68);RefreshVisuals();
            Check("screenshot rising graze is unharmed",ContactUnhurt(1)&&a.state<900);
            yield return null;yield return new WaitForEndOfFrame();SaveScreen(output,"contact-rising-graze-safe");
            a=ContactFixture();player.X=149;player.Y=a.Top-1;player.vy256=-512;TickActor(a,default,a.Top+1);RefreshVisuals();
            Check("screenshot edge stomp actually defeats enemy",!area.underwater&&a.state==900&&player.VY>0&&score==100&&ContactUnhurt(1));
            yield return null;yield return new WaitForEndOfFrame();SaveScreen(output,"contact-edge-stomp");
            string result=$"MARIO_CONTACT_{(before==smokeErrors?"PASS":"FAIL")} checks={count} errors={smokeErrors-before}";
            File.WriteAllLines(Path.Combine(output,"contact-checks.txt"),checks);File.WriteAllText(Path.Combine(output,"contact-result.txt"),result);Debug.Log(result);
        }
    }
}
