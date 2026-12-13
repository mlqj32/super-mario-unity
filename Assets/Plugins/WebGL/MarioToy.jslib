mergeInto(LibraryManager.library, {
  MarioToyReady: function () { return window.MarioToy && window.MarioToy.loaded ? 1 : 0; },
  MarioToyMobile: function () { return window.MarioToy && window.MarioToy.mobile ? 1 : 0; },
  MarioToyHeld: function () { return window.MarioToy ? window.MarioToy.held() : 0; },
  MarioToyPressed: function () { return window.MarioToy ? window.MarioToy.consume() : 0; },
  MarioToyState: function (mode) { if (window.MarioToy) window.MarioToy.setMode(mode); }
});
