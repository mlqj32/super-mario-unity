mergeInto(LibraryManager.library, {
  MarioToyHeld: function () { return window.MarioToy ? window.MarioToy.held() : 0; },
  MarioToyPressed: function () { return window.MarioToy ? window.MarioToy.consume() : 0; },
  MarioToyState: function (mode) { if (window.MarioToy) window.MarioToy.setMode(mode); }
});
