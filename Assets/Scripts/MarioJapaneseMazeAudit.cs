using System;
using System.Linq;

namespace Mario
{
    public sealed partial class MarioGame
    {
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
