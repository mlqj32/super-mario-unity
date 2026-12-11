using System.Runtime.InteropServices;
using UnityEngine;

namespace Mario
{
    public sealed partial class MarioGame
    {
        bool webTouchUI;
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int MarioToyMobile();
        [DllImport("__Internal")] static extern int MarioToyHeld();
        [DllImport("__Internal")] static extern int MarioToyPressed();
        [DllImport("__Internal")] static extern void MarioToyState(int mode);
#endif
        // Physical and virtual input share the same menu consumption and jump buffering.
        internal static void MergeWebInput(ref MarioInputFrame f,int held,int pressed)
        {
            // A tap can start and end between Unity frames. Preserve that edge
            // for menu navigation, just as we do for jump and fire.
            int horizontal=(held&3)!=0?held:pressed,vertical=(held&12)!=0?held:pressed;
            if((horizontal&3)!=0)f.direction.x=((horizontal&2)!=0?1:0)-((horizontal&1)!=0?1:0);
            if((vertical&12)!=0)f.direction.y=((vertical&4)!=0?1:0)-((vertical&8)!=0?1:0);
            f.jump|=(held&16)!=0;f.jumpPressed|=(pressed&16)!=0;
            f.fire|=(held&32)!=0;f.firePressed|=(pressed&32)!=0;
            f.accept|=(pressed&16)!=0;f.skip|=(pressed&16)!=0;
            f.cancel|=(pressed&32)!=0;f.pause|=(pressed&64)!=0;
            f.courses|=(pressed&128)!=0;f.mute|=(pressed&256)!=0;
        }
        static void ReadWebInput(ref MarioInputFrame input)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            MergeWebInput(ref input,MarioToyHeld(),MarioToyPressed());
#endif
        }
        void PublishWebState()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            webTouchUI=MarioToyMobile()!=0;
            MarioToyState(CurrentMenu==MenuPage.Death?2:CurrentMenu!=MenuPage.None?1:SyobonActive?3:0);
#endif
        }
        // Also handles WebView visibility changes when Unity's focus event is absent.
        public void WebSuspend()
        {if(SimulationActive)PauseGame();ClearRestartInput();}
    }
}
