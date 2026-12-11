const assert=require('node:assert/strict');
const ToyInput=require('../Assets/WebGLTemplates/MarioToy/toy-input.js');
const input=new ToyInput();let checks=0;
function equal(actual,expected,message){assert.equal(actual,expected,message);checks++;}
input.set(1,2);input.set(2,32);input.set(3,16);
equal(input.held(),50,'Three fingers: run right and jump');
equal(input.consume(),50,'All presses reach next game frame');
equal(input.consume(),0,'Held buttons never generate repeated press edges');
input.set(3,0);equal(input.held(),34,'Jump release preserves run and direction');
input.set(1,1);equal(input.held(),33,'Slide direction without lifting finger');
equal(input.consume(),1,'Slide produces the new direction edge');
input.set(4,32);input.set(2,0);equal(input.held(),33,'Two pointers on one button retain ownership');
equal(input.consume(),0,'Second pointer does not retrigger a held action');
input.clear();equal(input.held(),0,'Focus loss clears held state');equal(input.consume(),0,'Focus loss clears buffered presses');
input.set(1,16);input.set(1,0);equal(input.held(),0,'Tap between render frames is released');equal(input.consume(),16,'Very short tap is not lost');
input.set(1,6);equal(input.held(),6,'Diagonal climb and move');
input.clear();input.set(1,1);input.set(2,2);equal(input.held(),3,'Opposite directions preserved for neutral C# resolution');
input.clear();for(const bit of [4,8,16,32,64,128,256]){input.set(99,bit);equal(input.consume(),bit,'Every base action has an edge');input.set(99,0);}
console.log(`TOY_INPUT_PASS checks=${checks}`);
