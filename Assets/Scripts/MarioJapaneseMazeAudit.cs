using System;
using System.Linq;

namespace Mario
{
    public sealed partial class MarioGame
    {
        public void RunJapanese53Audit(Action<string,bool,string> record)
        {
            void Check(string n,bool pass,string detail="")=>record("Japanese 5-3: "+n,pass,detail);
            foreach(int form in new[]{1,2,3})
            {
                power=form;LoadLevel("J-5-3");invulnerable=10000;
                var gate=actors.Single(a=>a.data.type=="LoopGate");
                Check("new run rearms ground loop form="+form,!gate.triggered,"");
                Check("reference gate coordinates form="+form,gate.x==1024&&gate.data.begin==-64,
                    "x="+gate.x+" feet="+gate.data.begin);
                for(int attempt=0;attempt<2;attempt++)
                {
                    player.X=1000;player.Y=0;player.vx4096=player.vy256=0;player.grounded=true;
                    cameraX=888;standing=null;ClearJumpAssist();bool returned=false;
                    for(int tick=0;tick<40&&phase==GamePhase.Playing;tick++)
                    {Step(new Controls{horizontal=1});if(player.X<900){returned=true;break;}}
                    Check("wrong ground route still loops form="+form+" attempt="+attempt,
                        returned&&!gate.triggered&&!SolidOverlaps(PlayerBounds),"x="+player.X+" phase="+phase);
                }
                // Use the real underground exit, then keep simulating after
                // the transfer: arrival-only checks miss the next-frame rewind.
                power=form;LoadLevel("J-5-3",1);invulnerable=10000;
                var exit=actors.Single(a=>a.data.type=="PipeSideEntry"&&a.x==460);
                player.X=exit.x-12;player.Y=exit.y;player.vx4096=player.vy256=0;player.grounded=true;
                cameraX=336;standing=null;ClearJumpAssist();
                for(int tick=0;tick<90&&location==1&&phase==GamePhase.Playing;tick++)Step(new Controls{horizontal=1});
                Check("underground route returns past loop form="+form,location==2&&player.X>=1338,"location="+location+" x="+player.X);
                gate=actors.Single(a=>a.data.type=="LoopGate");
                Check("passed gate is consumed on arrival form="+form,gate.triggered,"");
                for(int tick=0;tick<18&&phase==GamePhase.Playing;tick++)Step(new Controls{horizontal=tick>=8?1:0});
                Check("standing and walking after exit do not rewind form="+form,
                    location==2&&player.X>=1338&&phase==GamePhase.Playing,"x="+player.X+" y="+player.Y+" phase="+phase);
            }
            NewGame("J-5-3");checkpointLocation=0;checkpointX=2000;Die();CompleteDeath();
            Check("checkpoint respawn consumes earlier loop",phase==GamePhase.Playing&&
                actors.Single(a=>a.data.type=="LoopGate").triggered&&player.X==2000,"");
            for(int tick=0;tick<10&&phase==GamePhase.Playing;tick++)Step(new Controls{horizontal=1});
            Check("checkpoint movement does not rewind",phase==GamePhase.Playing&&player.X>=2000,"x="+player.X);
            NewGame("1-1");
        }
        public void RunJapaneseMazeAudit(Action<string,bool,string> record)
        {
            void Check(string n,bool pass,string detail="")=>record("Japanese maze: "+n,pass,detail);
            foreach(string id in new[]{"J-3-4","J-6-4","J-8-4"})
            {
                NewGame(id);var gates=actors.Where(a=>a.data.type=="LoopGate").OrderBy(a=>a.x).Select(a=>a.data.Copy()).ToArray();
                foreach(var spec in gates)
                {
                    NewGame(id);invulnerable=10000;
                    var gate=actors.First(a=>a.data.type=="LoopGate"&&a.x==spec.x);
                    foreach(var before in actors.Where(a=>a.data.type=="LoopGate"&&a.x<gate.x))before.triggered=true;
                    if(spec.begin<0){
                        player.X=gate.x;player.Y=0;player.grounded=true;TickActor(gate,default,0);
                        Check(id+" forbidden passage loops",!gate.triggered&&player.X<gate.x-100,"x="+player.X);continue;
                    }
                    // Approach each route checkpoint across its actual floor.
                    // Hazard immunity isolates route geometry, not full-run skill.
                    player.X=gate.x-6;player.Y=spec.begin;player.vx4096=player.vy256=0;
                    cameraX=Math.Max(0,player.X-112);player.grounded=false;standing=null;
                    for(int f=0;f<28&&!gate.triggered&&phase==GamePhase.Playing;f++)Step(new Controls{horizontal=1});
                    Check(id+" gate "+gate.x+" walkable correct lane",gate.triggered&&(mazeCorrect==1||(spec.section==1&&mazePasses==0&&player.X>=gate.x)),
                        "x="+player.X+" feet="+player.Y+" expected="+spec.begin+" correct="+mazeCorrect);
                }
            }
            foreach(string id in new[]{"J-3-4","J-6-4","J-8-4"})
            foreach(int size in new[]{1,2})
            {
                NewGame(id);var specs=actors.Where(a=>a.data.type=="LoopGate").OrderBy(a=>a.x).Select(a=>a.data.Copy()).ToArray();
                for(int i=0;i<specs.Length;i++){
                    NewGame(id);power=size;
                    var gate=actors.First(a=>a.data.type=="LoopGate"&&a.x==specs[i].x);
                    foreach(var before in actors.Where(a=>a.data.type=="LoopGate"&&a.x<gate.x))before.triggered=true;
                    mazePasses=gate.data.section-1;mazeCorrect=0;
                    player.X=gate.x+1;player.Y=48;player.grounded=true;TickActor(gate,default,48);
                    Check(id+" retry "+gate.x+" size="+size,!SolidOverlaps(PlayerBounds)&&!gate.triggered&&player.X<gate.x,
                        "return="+player.X+","+player.Y);
                }
            }
            NewGame("J-8-4");
            var secondPipe=actors.First(a=>a.data.type=="PipeEntry"&&a.x==1440);
            var destination=level.locations[secondPipe.data.targetLocation];
            Check("8-4 second pipe uses reference page seven",destination.area==0&&destination.x==1850&&destination.y==32,
                "destination="+destination.area+":"+destination.x+","+destination.y);
            player.X=1450;player.Y=32;player.grounded=true;invulnerable=10000;
            for(int f=0;f<120&&location==0;f++)Step(new Controls{down=true});
            Check("8-4 corrected pipe transports through normal input",location==secondPipe.data.targetLocation&&player.X==1850&&player.Y==32&&!SolidOverlaps(PlayerBounds),
                "location="+location+" position="+player.X+","+player.Y);
            // Completed pairs must not become a new first gate when a later
            // pair sends the player back across their shared boundary.
            NewGame("J-3-4");invulnerable=10000;
            var all=actors.Where(a=>a.data.type=="LoopGate").OrderBy(a=>a.x).ToArray();
            all[0].triggered=all[1].triggered=true;mazePasses=1;mazeCorrect=0;all[2].triggered=true;
            player.X=all[3].x;player.Y=0;player.grounded=true;TickActor(all[3],default,0);
            Check("failed second pair retains completed first pair",all[0].triggered&&all[1].triggered&&!all[2].triggered&&!all[3].triggered);
            Check("failed pair clears both counters",mazePasses==0&&mazeCorrect==0);
            NewGame("1-1");
        }
    }
}
