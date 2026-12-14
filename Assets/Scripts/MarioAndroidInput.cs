using UnityEngine;

namespace Mario
{
    public sealed partial class MarioGame
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        int androidHeld;
        Texture2D touchDisc;
        readonly int[] touchBits={1,2,4,8,32,16,128,64};
        Rect TouchButton(int bit)
        {
            Rect safe=Screen.safeArea;
            float unit=Mathf.Clamp(safe.height/7f,48,100),pad=unit*.22f;
            float left=safe.x+pad,top=Screen.height-safe.yMax+pad;
            float bottom=Screen.height-safe.y-pad-unit*1.4f;
            float right=safe.xMax-pad-unit;
            if(bit==1)return new Rect(left,bottom-unit*.55f,unit,unit);
            if(bit==2)return new Rect(left+unit*1.85f,bottom-unit*.55f,unit,unit);
            if(bit==4)return new Rect(left+unit*.925f,bottom-unit*1.48f,unit,unit);
            if(bit==8)return new Rect(left+unit*.925f,bottom+unit*.38f,unit,unit);
            // Match the Toy layout: B upper-left, A lower-right.
            if(bit==32)return new Rect(right-unit*1.3f,bottom-unit*1.08f,unit,unit);
            if(bit==16)return new Rect(right,bottom-unit*.25f,unit,unit);
            return new Rect(bit==64?right:safe.x+pad,top,unit*.75f,unit*.75f);
        }
        void ReadAndroidInput(ref MarioInputFrame input)
        {
            webTouchUI=true;
            int held=0;
            foreach(var touch in Input.touches)
            {
                if(touch.phase==TouchPhase.Ended||touch.phase==TouchPhase.Canceled)continue;
                var point=new Vector2(touch.position.x,Screen.height-touch.position.y);
                foreach(int bit in touchBits)
                {
                    Rect r=TouchButton(bit);
                    if((point-r.center).sqrMagnitude<=r.width*r.width*.25f)held|=bit;
                }
            }
            MergeWebInput(ref input,held,held&~androidHeld);androidHeld=held;
            if(Input.GetKeyDown(KeyCode.Escape))input.cancel=input.pause=true;
        }
        void DrawAndroidControls()
        {
            if(touchDisc==null)
            {
                touchDisc=new Texture2D(96,96,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear};
                var pixels=new Color[96*96];
                for(int y=0;y<96;y++)for(int x=0;x<96;x++)
                {
                    float radius=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(48,48));
                    float edge=Mathf.Clamp01(48-radius);
                    float light=radius>44?.78f:Mathf.Lerp(.20f,.32f,y/96f);
                    pixels[y*96+x]=new Color(light,light,light,edge*.94f);
                }
                touchDisc.SetPixels(pixels);touchDisc.Apply();
            }
            foreach(int bit in touchBits)
            {
                Rect r=TouchButton(bit);bool pressed=(androidHeld&bit)!=0;
                if(pressed){float inset=r.width*.04f;r=new Rect(r.x+inset,r.y+inset,r.width-2*inset,r.height-2*inset);}
                Color old=GUI.color;
                GUI.color=bit==16?new Color(1,.72f,.27f):bit==32?new Color(.35f,.86f,1):new Color(.72f,.80f,1);
                if(pressed)GUI.color=Color.Lerp(GUI.color,Color.white,.5f)*1.7f;
                GUI.DrawTexture(r,touchDisc);GUI.color=old;
                float scale=r.width/40;
                if(bit==16||bit==32)Text(bit==16?"A":"B",r.center.x-4*scale,r.center.y-4*scale,scale);
                else if(bit==64)
                {
                    Fill(new Rect(r.center.x-r.width*.15f,r.center.y-r.height*.2f,r.width*.1f,r.height*.4f),Color.white);
                    Fill(new Rect(r.center.x+r.width*.05f,r.center.y-r.height*.2f,r.width*.1f,r.height*.4f),Color.white);
                }
                else if(bit==128)
                {for(int row=0;row<2;row++)for(int col=0;col<2;col++)Fill(new Rect(r.center.x+(col-.5f)*r.width*.25f-r.width*.08f,r.center.y+(row-.5f)*r.height*.25f-r.height*.08f,r.width*.16f,r.height*.16f),Color.white);}
                else
                {
                    // Draw arrows geometrically so platform emoji fonts never apply.
                    for(int i=0;i<9;i++)
                    {
                        float span=(9-i)*r.width/28,offset=(i-4)*r.width/28;
                        Rect line=bit<=2?new Rect(r.center.x+(bit==2?offset:-offset),r.center.y-span/2,r.width/26,span):
                            new Rect(r.center.x-span/2,r.center.y+(bit==8?offset:-offset),span,r.width/26);
                        Fill(line,Color.white);
                    }
                }
            }
        }
#else
        void ReadAndroidInput(ref MarioInputFrame input){}
        void DrawAndroidControls(){}
#endif
    }
}
