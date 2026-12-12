using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Mario
{
    public sealed partial class MarioGame
    {
        public void RunRestartAudit(Action<string,bool,string> record)
        {
            void Check(string n,bool p,string d="")=>record("Restart: "+n,p,d);
            foreach(string id in new[]{"1-1","J-1-1"})
            {
                foreach(int form in new[]{1,2,3})
                {
                    NewGame(id);power=form;star=123;invulnerable=45;score=1200;coins=7;
                    player.X=400;player.Y=16;player.vx4096=4096;checkpointX=320;checkpointLocation=0;
                    PauseGame();RequestRestart();int before=frame;Step(new Controls{horizontal=1});
                    Check(id+" modal freezes gameplay form="+form,menuRestart&&phase==GamePhase.Paused&&frame==before&&player.X==400);
                    Check("default Enter cancels and consumes input",HandleRestartInput(true,false,false,false)&&!menuRestart&&phase==GamePhase.Paused);
                    Check("cancel preserves state",power==form&&star==123&&invulnerable==45&&score==1200&&coins==7&&lives==StartingLives&&player.X==400&&player.vx4096==4096);
                    RequestRestart();Check("Escape cancels",HandleRestartInput(false,true,false,false)&&!menuRestart&&phase==GamePhase.Paused);
                    RequestRestart();HandleRestartInput(false,false,true,false);
                    Check("selection leaves dialog open",menuRestart&&restartConfirmSelected);
                    Check("confirm consumes input",HandleRestartInput(true,false,false,false));
                    Check("confirmed restart starts small at course entrance",level.id==id&&phase==GamePhase.Playing&&power==1&&PlayerHeight==16&&location==0&&checkpointX==0&&checkpointLocation==0&&player.X<100);
                    Check("restart clears temporary state",star==0&&invulnerable==0&&powerFreeze==0&&playerFirePose==0&&!inTransport&&standing==null&&climbing==null&&!player.crouched);
                    Check("restart resets timer and motion",timeLeft==level.timeLimit&&timerFrames==0&&player.vx4096==0&&player.vy256==0&&queuedInput.Equals(default(Controls))&&accumulator==0);
                    Check("restart preserves totals and closes menus",score==1200&&coins==7&&lives==StartingLives&&!menuRestart&&!menuLevels&&!menuSettings);
                    player.X=90;ConfirmRestart();Check("duplicate confirmation is ignored",player.X==90&&lives==StartingLives);
                }
                foreach(int tick in new[]{0,30,149,150})
                {
                    NewGame(id);power=3;star=100;invulnerable=42;checkpointX=320;checkpointLocation=0;score=900;coins=2;
                    Die();phaseFrames=tick;
                    Check("death skip consumed at tick "+tick,HandleRestartInput(false,false,false,true));
                    Check(id+" quick respawn uses checkpoint and small form",phase==GamePhase.Playing&&lives==StartingLives-1&&power==1&&player.X==320&&player.Y==176&&cameraX==256&&star==0&&invulnerable==0);
                    Check("respawn preserves score and resets timer",score==900&&coins==2&&timeLeft==level.timeLimit&&phaseFrames==0);
                    CompleteDeath();Check("repeated death completion cannot deduct life",lives==StartingLives-1&&phase==GamePhase.Playing);
                }
                NewGame(id);Die();for(int i=0;i<150;i++)Step(default);
                Check("normal death animation still plays",phase==GamePhase.Dying&&lives==StartingLives);
                Step(default);CompleteDeath();Check("automatic completion deducts exactly once",phase==GamePhase.Playing&&lives==StartingLives-1&&power==1);
                NewGame(id);lives=1;power=3;Die();HandleRestartInput(true,false,false,false);CompleteDeath();Step(default);
                Check("last life skip ends game without new campaign",phase==GamePhase.GameOver&&lives==0&&power==1);
                NewGame(id);lives=1;Die();phaseFrames=150;Step(default);
                Check("last life automatic completion ends game",phase==GamePhase.GameOver&&lives==0);
                NewGame(id);power=3;LoadLevel(id);
                Check("normal level loading retains power",power==3);
                PauseGame();RequestRestart();LoadLevel(id);Check("new level clears stale confirmation",!menuRestart&&phase==GamePhase.Playing);
            }
            foreach(string id in new[]{"1-2","2-2","4-2","7-2"})
            foreach(bool quick in new[]{true,false})
            {
                NewGame(id);
                Check(id+" first entry retains pipe introduction",location==0&&autoWalk&&checkpointLocation==1&&checkpointX==0);
                for(int f=0;f<400&&location==0&&phase==GamePhase.Playing;f++)Step(default);
                Check(id+" introduction reaches playable area",location==1&&!autoWalk&&!inTransport);
                score=700;coins=3;power=3;Die();
                if(quick)HandleRestartInput(true,false,false,false);
                else for(int f=0;f<151;f++)Step(default);
                Check(id+" death skips introduction quick="+quick,phase==GamePhase.Playing&&location==1&&!autoWalk&&!inTransport,
                    "location="+location+" phase="+phase);
                Check(id+" in-course respawn preserves totals and costs one life",lives==StartingLives-1&&score==700&&coins==3&&power==1&&timeLeft==level.timeLimit);
                // Exercise actual checkpoint acquisition in the playable area.
                var floor=actors.Find(a=>a.Solid&&!a.data.hidden&&a.x+a.w>areaWidth*.6f&&a.x<areaWidth*.7f&&a.Top==0);
                Check(id+" midpoint fixture has floor",floor!=null);
                if(floor!=null){
                    player.X=Mathf.Max(areaWidth*.6f,floor.x);player.Y=floor.Top;player.grounded=true;invulnerable=10000;
                    Step(default);float savedX=checkpointX;
                    Check(id+" playable area records midpoint",savedX>0&&checkpointLocation==1);
                    Die();CompleteDeath();
                    Check(id+" midpoint respawn stays inside",location==1&&player.X==savedX&&!autoWalk&&!inTransport&&(!area.underwater||player.Y+PlayerHeight<=176));
                }
            }
            NewGame("1-2");LoadLocation(2);Die();CompleteDeath();
            Check("bonus-room death returns to playable course entrance",location==1&&!autoWalk&&checkpointX==0);
            foreach(var course in Levels)
            {
                NewGame(course.id);lives=1;score=800;coins=4;power=3;
                Die();CompleteDeath();
                var again=MenuItems().Find(item=>item.id=="again");
                Check(course.id+" last life exposes play again",phase==GamePhase.GameOver&&again!=null);
                again?.activate();
                string expected=(course.Japanese?"J-":"")+course.World+"-1";
                Check(course.id+" play again restarts current world",level.id==expected&&phase==GamePhase.Playing,
                    "expected="+expected+" actual="+level.id);
                Check(course.id+" play again resets run totals",lives==StartingLives&&power==1&&score==0&&coins==0&&checkpointX==0&&location==0);
            }
            foreach(string id in new[]{"8-4","J-8-4"})
            {
                NewGame(id);phase=GamePhase.Victory;MenuItems().Find(item=>item.id=="again").activate();
                Check(id+" victory replay still starts campaign",level.id==(id.StartsWith("J-")?"J-1-1":"1-1"));
            }
            StartSyobon(4);phase=GamePhase.Victory;MenuItems().Find(item=>item.id=="again").activate();
            Check("cat replay unchanged",SyobonActive&&syobon.Stage==1&&syobon.Remaining==StartingLives);
            StopSyobon();
            foreach(char c in "立即复活跳过动画确认重玩本关从起点以小马里奥重新开始保留分数金币和生命取消左右选择回车")
                Check("UI glyph "+c,PixelLibrary.Glyph(c)!=null);
            NewGame("1-1");
        }

        IEnumerator RestartSmoke(string output)
        {
            int before=smokeErrors,count=0;var checks=new List<string>();
            RunRestartAudit((n,p,d)=>{count++;checks.Add((p?"PASS ":"FAIL ")+n+" "+d);SmokeCheck(p,n+" "+d);});
            NewGame("1-1");for(int i=0;i<40;i++)Step(default);power=3;Die();RefreshVisuals();
            yield return null;yield return new WaitForEndOfFrame();SaveScreen(output,"restart-death-prompt");
            HandleRestartInput(true,false,false,false);
            yield return null;yield return new WaitForEndOfFrame();SaveScreen(output,"restart-quick-respawn");
            for(int i=0;i<40;i++)Step(default);power=3;RefreshVisuals();PauseGame();RequestRestart();
            yield return null;yield return new WaitForEndOfFrame();SaveScreen(output,"restart-confirmation");
            ConfirmRestart();for(int i=0;i<40;i++)Step(default);RefreshVisuals();
            yield return null;yield return new WaitForEndOfFrame();SaveScreen(output,"restart-small-mario");
            string result="MARIO_RESTART_"+(smokeErrors==before?"PASS":"FAIL")+" checks="+count+" errors="+(smokeErrors-before);
            File.WriteAllLines(Path.Combine(output,"restart-checks.txt"),checks);File.WriteAllText(Path.Combine(output,"restart-result.txt"),result);Debug.Log(result);
        }
    }
}
