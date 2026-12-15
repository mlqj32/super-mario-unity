// Exercise the production DOM event adapter without requiring a phone or a browser.
const vm=require('node:vm'),fs=require('node:fs'),assert=require('node:assert/strict');
const ToyInput=require('../Assets/WebGLTemplates/MarioToy/toy-input.js');
let checks=0;
function eq(actual,expected,label){assert.equal(actual,expected,label);checks++;}
class Element {
  constructor(bit){this.dataset={bit};this.handlers={};this.classes=new Set();this.attributes={};this.classList={toggle:(name,on)=>on?this.classes.add(name):this.classes.delete(name),add:name=>this.classes.add(name),remove:name=>this.classes.delete(name)};}
  addEventListener(name,handler,options){(this.handlers[name]??=[]).push(handler);(this.listenerOptions??={})[name]=options;}
  emit(name,data={}){for(const handler of this.handlers[name]||[])handler({button:0,preventDefault(){},...data});}
  setPointerCapture(){} focus(){} setAttribute(key,value){this.attributes[key]=value;}
  getBoundingClientRect(){return {left:0,top:0,width:156,height:156};}
}
function setup(navigator,width=1280,height=720){
  const ids=Object.fromEntries(['unity-canvas','dpad','touch-controls','notice','fullscreen','jump-label','fire-label','touch-hint','loading','status','retry'].map(id=>[id,new Element()]));
  const buttons=[1,2,4,8,16,32,64,128,256].map(bit=>new Element(bit)),body=new Element();
  ids.dpad.contains=button=>Number(button.dataset.bit)<16;
  const document=new Element();Object.assign(document,{body,hidden:false,getElementById:id=>ids[id],querySelectorAll:()=>buttons,querySelector:selector=>buttons.find(button=>button.dataset.bit===(selector==='.jump'?16:32))});
  const viewport={width,height};
  const window=new Element(),context={window,document,navigator,ToyInput,matchMedia:query=>({matches:query==='(max-width: 600px)'?viewport.width<=600:query==='(max-width: 1024px) and (max-height: 500px)'?viewport.width<=1024&&viewport.height<=500:false}),setTimeout:()=>0,clearTimeout(){},location:{reload(){}}};
  vm.runInNewContext(fs.readFileSync(require.resolve('../Assets/WebGLTemplates/MarioToy/toy.js'),'utf8'),context);
  const bridge={};
  vm.runInNewContext(fs.readFileSync(require.resolve('../Assets/Plugins/WebGL/MarioToy.jslib'),'utf8'),
    {window,LibraryManager:{library:bridge},mergeInto:Object.assign});
  return {api:window.MarioToy,bridge,ids,buttons,body,document,window,viewport,button:bit=>buttons.find(button=>button.dataset.bit===bit)};
}
const t=setup({userAgent:'Android Mobile',maxTouchPoints:5,platform:'Linux'});
eq(t.ids['touch-controls'].hidden,false,'Phone shows gamepad');
for(const name of ['touchstart','touchmove','contextmenu','selectstart','dragstart']){
  let prevented=false;
  t.ids['touch-controls'].emit(name,{cancelable:true,preventDefault(){prevented=true;}});
  eq(prevented,true,`${name} cancels native long-press defaults`);
}
eq(t.ids['touch-controls'].listenerOptions.touchstart.passive,false,'Touch start cancellation is not passive');
eq(t.ids['touch-controls'].listenerOptions.touchmove.passive,false,'Touch move cancellation is not passive');
let nonCancelablePrevented=false;
t.ids['touch-controls'].emit('touchstart',{cancelable:false,preventDefault(){nonCancelablePrevented=true;}});
eq(nonCancelablePrevented,false,'Non-cancelable touch avoids invalid preventDefault');
eq(setup({userAgent:'Windows NT',maxTouchPoints:0,platform:'Win32'}).ids['touch-controls'].hidden,true,'Desktop hides gamepad');
eq(setup({userAgent:'Macintosh Safari',maxTouchPoints:5,platform:'MacIntel'}).ids['touch-controls'].hidden,false,'Desktop-UA iPad shows gamepad');
const preview=setup({userAgent:'Windows NT',maxTouchPoints:0,platform:'Win32'},375);
eq(preview.api.mobile,true,'Toy narrow preview uses clean mobile UI despite desktop UA');
eq(preview.ids['touch-controls'].hidden,false,'Narrow preview retains necessary touch controls');
preview.viewport.width=844;preview.viewport.height=390;preview.window.emit('resize');eq(preview.api.mobile,true,'Landscape Toy preview also keeps the mobile layout with desktop UA');
preview.viewport.width=1280;preview.window.emit('resize');eq(preview.api.mobile,false,'Widening a desktop preview restores desktop UI');
preview.window.emit('pointerdown',{pointerType:'touch'});eq(preview.api.mobile,true,'Real touch enables mobile controls in unknown WebViews');
preview.window.emit('resize');eq(preview.api.mobile,true,'Touch mode survives landscape rotation');
t.button(64).emit('pointerdown',{pointerId:100});eq(t.api.consume(),64,'Mobile pause remains available without desktop toolbar');t.button(64).emit('pointerup',{pointerId:100});
t.api.setMode(0);
t.ids.dpad.emit('pointerdown',{pointerId:1,clientX:148,clientY:78});
t.button(32).emit('pointerdown',{pointerId:2});t.button(16).emit('pointerdown',{pointerId:3});
eq(t.api.held(),50,'DOM multi-touch reaches bridge');eq(t.api.consume(),50,'Bridge receives one edge per action');
eq(t.button(16).classes.has('pressed'),true,'A has visible pressed feedback');eq(t.button(2).classes.has('pressed'),true,'D-pad has visible pressed feedback');
t.ids['touch-controls'].emit('touchstart',{cancelable:true});t.ids['touch-controls'].emit('touchmove',{cancelable:true});
eq(t.api.held(),50,'Native gesture suppression preserves held multi-touch input');
t.button(16).emit('pointercancel',{pointerId:3});eq(t.api.held(),34,'OS touch cancellation releases only cancelled finger');
t.ids.dpad.emit('pointermove',{pointerId:1,clientX:5,clientY:78});eq(t.api.held(),33,'Captured drag changes direction');
t.ids.dpad.emit('lostpointercapture',{pointerId:1});eq(t.api.held(),32,'Lost capture releases direction');
t.button(32).emit('lostpointercapture',{pointerId:2});eq(t.api.held(),0,'Lost action capture releases action');
t.api.consume();t.ids.dpad.emit('pointerdown',{pointerId:201,clientX:78,clientY:148});
t.button(16).emit('pointerdown',{pointerId:202});
eq(t.api.consume(),24,'Down plus A reaches Unity together for crouch jump');
t.button(16).emit('pointerup',{pointerId:202});eq(t.api.held(),8,'Releasing A keeps down held');
t.ids.dpad.emit('pointerup',{pointerId:201});eq(t.api.held(),0,'Crouch jump releases both pointers cleanly');
t.api.consume();t.api.setMode(3);eq(t.ids['fire-label'].textContent,'暂停','Cat B has useful pause label');
t.button(32).emit('pointerdown',{pointerId:4});eq(t.api.consume(),64,'Cat B pauses instead of unused fire');
eq(t.button(32).classes.has('pressed'),true,'Cat B still has pressed feedback');
t.button(32).emit('pointerup',{pointerId:4});t.api.setMode(1);
t.button(32).emit('pointerdown',{pointerId:5});eq(t.api.consume(),32,'Menu B returns');t.button(32).emit('pointerup',{pointerId:5});
t.button(16).emit('pointerdown',{pointerId:6});t.button(16).emit('pointerup',{pointerId:6});eq(t.api.consume(),16,'Tap between engine frames reaches confirmation');
let suspends=0;
eq(t.api.loaded,false,'Runtime waits for loader readiness');
eq(t.bridge.MarioToyReady(),0,'Compiled bridge waits before load');
t.button(16).emit('pointerdown',{pointerId:101});
t.ids.dpad.emit('pointerdown',{pointerId:102,clientX:148,clientY:78});
t.api.ready({SendMessage:(object,method)=>{
  eq(object,'Super Mario Bros. / Native Unity','Correct scene root');
  eq(method,'WebSuspend','Correct focus callback');suspends++;
}});
eq(t.api.loaded,true,'Loader readiness remains available for a late scene Awake');
eq(t.bridge.MarioToyReady(),1,'Late scene reads persistent readiness through compiled bridge');
eq(t.bridge.MarioToyReady(),1,'Readiness is not consumed by an earlier frame');
eq(t.api.held(),0,'Loader clears held input before readiness');
eq(t.api.consume(),0,'Loader drops loading confirmation edges');
eq(t.ids.loading.hidden,true,'Ready exposes game');
t.api.ready({SendMessage:()=>assert.fail('Duplicate ready must not replace/reset runtime')});
eq(t.api.loaded,true,'Duplicate readiness is ignored');
t.ids.dpad.emit('pointermove',{pointerId:102,clientX:148,clientY:78});
eq(t.api.held(),0,'Loading direction pointer cannot reactivate on drag');
t.button(16).emit('pointerdown',{pointerId:7});t.document.hidden=true;t.document.emit('visibilitychange');
eq(t.api.held(),0,'Hidden page releases all input');eq(t.api.consume(),0,'Hidden page drops stale edges');eq(suspends,1,'Hidden page pauses simulation');
t.ids.dpad.emit('pointerdown',{pointerId:9,clientX:148,clientY:78});t.window.emit('resize');
t.ids.dpad.emit('pointermove',{pointerId:9,clientX:148,clientY:78});eq(t.api.held(),0,'Rotation does not reactivate an old pointer');
console.log(`TOY_BROWSER_EVENTS_PASS checks=${checks}`);
