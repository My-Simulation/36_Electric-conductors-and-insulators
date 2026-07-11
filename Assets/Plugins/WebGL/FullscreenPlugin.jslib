mergeInto(LibraryManager.library, {
  RequestFullscreen: function () {
    if (typeof window.UnityFullscreenToggle === 'function') {
      window.UnityFullscreenToggle();
    }
  }
});