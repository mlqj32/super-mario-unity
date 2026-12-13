(() => {
  'use strict';
  const input=new ToyInput(),buttons=[...document.querySelectorAll('[data-bit]')];
  const canvas=document.getElementById('unity-canvas'),pad=document.getElementById('dpad');
  let instance=null,mode=-1,noticeTimer;
  const mobileDevice=/Android|iPhone|iPad|iPod|Mobile|HarmonyOS/i.test(navigator.userAgent)||
    (navigator.maxTouchPoints>1&&(navigator.platform==='MacIntel'||matchMedia('(pointer: coarse)').matches));
  let mobile=false,touchDetected=false;
  function updateLayout(){
    // Toy's phone preview can use a desktop UA inside a narrow iframe.
    mobile=mobileDevice||touchDetected||matchMedia('(max-width: 600px)').matches||matchMedia('(max-width: 1024px) and (max-height: 500px)').matches;
    document.body.classList.toggle('mobile',mobile);
    document.getElementById('touch-controls').hidden=!mobile;
  }
  updateLayout();
  // Cancel native long-press gestures before a WebView opens a callout or
  // supplies haptic feedback. Pointer events remain the only game input path.
  const touchControls=document.getElementById('touch-controls');
  const preventNativeGesture=event=>{if(event.cancelable)event.preventDefault();};
  for(const name of ['touchstart','touchmove'])
    touchControls.addEventListener(name,preventNativeGesture,{passive:false});
  for(const name of ['contextmenu','selectstart','dragstart'])
    touchControls.addEventListener(name,preventNativeGesture);
  const actionBit=button=>mode===3&&Number(button.dataset.bit)===32?64:Number(button.dataset.bit);
  function paint(){const bits=input.held();for(const button of buttons){const down=!!(bits&actionBit(button));button.classList.toggle('pressed',down);button.setAttribute('aria-pressed',String(down));}}
  function clear(){input.clear();paint();}
  function suspend(){clear();if(instance)instance.SendMessage('Super Mario Bros. / Native Unity','WebSuspend');}
  function notice(text){const n=document.getElementById('notice');n.textContent=text;n.classList.add('visible');clearTimeout(noticeTimer);noticeTimer=setTimeout(()=>n.classList.remove('visible'),3500);}
  function wake(){canvas.focus({preventScroll:true});}
  for(const button of buttons){
    if(pad.contains(button))continue;
    button.addEventListener('pointerdown',event=>{
      if(event.button!==0)return;event.preventDefault();wake();button.setPointerCapture(event.pointerId);
      input.set(event.pointerId,actionBit(button));paint();
    });
    const release=event=>{input.set(event.pointerId,0);paint();};
    button.addEventListener('pointerup',release);button.addEventListener('pointercancel',release);button.addEventListener('lostpointercapture',release);
    // Keyboard accessibility for the toolbar; pointer clicks already have an edge.
    button.addEventListener('click',event=>{if(event.detail===0){const bit=actionBit(button);input.set('keyboard',bit);input.set('keyboard',0);}});
  }
  const padPointers=new Set();
  function direction(event){
    const rect=pad.getBoundingClientRect(),x=(event.clientX-rect.left)/rect.width*2-1,y=(event.clientY-rect.top)/rect.height*2-1;
    if(Math.abs(x)>1.35||Math.abs(y)>1.35)return 0;
    return (x<-.30?1:x>.30?2:0)|(y<-.30?4:y>.30?8:0);
  }
  pad.addEventListener('pointerdown',event=>{if(event.button!==0)return;event.preventDefault();wake();pad.setPointerCapture(event.pointerId);padPointers.add(event.pointerId);input.set(event.pointerId,direction(event));paint();});
  pad.addEventListener('pointermove',event=>{if(padPointers.has(event.pointerId)){event.preventDefault();input.set(event.pointerId,direction(event));paint();}});
  const releasePad=event=>{padPointers.delete(event.pointerId);input.set(event.pointerId,0);paint();};
  pad.addEventListener('pointerup',releasePad);pad.addEventListener('pointercancel',releasePad);pad.addEventListener('lostpointercapture',releasePad);
  window.addEventListener('blur',suspend);
  document.addEventListener('visibilitychange',()=>{if(document.hidden)suspend();});
  window.addEventListener('pagehide',suspend);
  window.addEventListener('resize',()=>{clear();padPointers.clear();updateLayout();});
  window.addEventListener('pointerdown',event=>{if(event.pointerType==='touch'&&!mobile){touchDetected=true;updateLayout();}});
  document.addEventListener('contextmenu',event=>event.preventDefault());
  const fullscreen=document.getElementById('fullscreen');
  async function toggleFullscreen(){
    try{if(document.fullscreenElement)await document.exitFullscreen();else if(document.documentElement.requestFullscreen)await document.documentElement.requestFullscreen();else notice('当前容器不支持网页全屏，可旋转手机横屏游玩。');}
    catch{notice('当前容器未允许网页全屏，可旋转手机横屏游玩。');}
  }
  fullscreen.addEventListener('click',toggleFullscreen);
  document.addEventListener('keydown',event=>{if(event.code==='F11'||event.code==='Enter'&&event.altKey){event.preventDefault();toggleFullscreen();}});
  window.MarioToy={
    get loaded(){return instance!==null;},
    get mobile(){return mobile;},
    held:()=>input.held(),consume:()=>input.consume(),
    setMode(next){if(next===mode)return;mode=next;
      const jump=next===1?'确认':next===2?'立即复活':next===3?'跳跃 / 继续':'跳跃 / 游泳';
      const fire=next===1?'返回':next===3?'暂停':'加速 / 开火';
      document.getElementById('jump-label').textContent=jump;document.getElementById('fire-label').textContent=fire;
      document.querySelector('.jump').setAttribute('aria-label',jump);document.querySelector('.fire').setAttribute('aria-label',fire);
      document.getElementById('touch-hint').textContent=next===1?'方向选择 · A 确认 · B 返回':next===3?'方向移动自动加速 · A 跳跃 / 继续':'长按跳得更高 · 支持多指同时操作';
    },
    ready(value){
      if(instance)return;
      clear();padPointers.clear();instance=value;
      document.getElementById('loading').hidden=true;wake();
    },
    fail(message){document.getElementById('loading').hidden=false;document.getElementById('status').textContent='加载失败：'+message;document.getElementById('retry').hidden=false;}
  };
  document.getElementById('retry').addEventListener('click',()=>location.reload());
})();
