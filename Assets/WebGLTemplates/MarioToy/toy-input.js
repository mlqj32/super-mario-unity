// Pointer ownership, rather than synthetic keyboard events, allows true multi-touch.
(function(root){
  class ToyInput {
    constructor(){this.pointers=new Map();this.pending=0;}
    held(){let bits=0;for(const value of this.pointers.values())bits|=value;return bits;}
    set(id,bits){const before=this.held();if(bits)this.pointers.set(id,bits);else this.pointers.delete(id);this.pending|=this.held()&~before;}
    consume(){const result=this.pending;this.pending=0;return result;}
    clear(){this.pointers.clear();this.pending=0;}
  }
  if(typeof module!=='undefined')module.exports=ToyInput;else root.ToyInput=ToyInput;
})(typeof window!=='undefined'?window:this);
