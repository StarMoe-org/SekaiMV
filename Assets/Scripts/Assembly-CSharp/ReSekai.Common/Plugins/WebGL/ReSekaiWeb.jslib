// Page side of ReSekaiWeb.cs: downloads, the file chooser and IndexedDB sync.
mergeInto(LibraryManager.library, {
  ReSekaiWeb_Download: function (namePtr, mimePtr, dataPtr, length) {
    var name = UTF8ToString(namePtr);
    var blob = new Blob([HEAPU8.slice(dataPtr, dataPtr + length)], { type: UTF8ToString(mimePtr) });
    var url = URL.createObjectURL(blob);
    var a = document.createElement('a');
    a.href = url;
    a.download = name;
    a.style.display = 'none';
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(function () { URL.revokeObjectURL(url); }, 60000);
  },

  // state: -1 open, 0 cancelled, 1 picked (name + data).
  ReSekaiWeb_Pick: function (acceptPtr) {
    var accept = UTF8ToString(acceptPtr);
    var pick = { state: -1, name: '', data: null };
    Module.reSekaiPick = pick;
    var input = document.createElement('input');
    input.type = 'file';
    if (accept) input.accept = accept;
    input.style.display = 'none';
    var done = function (state) { if (pick.state < 0) pick.state = state; input.remove(); };
    input.addEventListener('change', function () {
      var file = input.files && input.files[0];
      if (!file) { done(0); return; }
      file.arrayBuffer().then(function (buffer) {
        pick.name = file.name;
        pick.data = new Uint8Array(buffer);
        done(1);
      }, function () { done(0); });
    });
    input.addEventListener('cancel', function () { done(0); });
    document.body.appendChild(input);
    input.click();
  },

  // -1 open, 0 nothing (cancelled or already taken), n + 1 for a picked file of n bytes.
  ReSekaiWeb_PickState: function () {
    var pick = Module.reSekaiPick;
    if (!pick) return 0;
    if (pick.state < 0) return -1;
    if (pick.state === 0) { Module.reSekaiPick = null; return 0; }
    return pick.data.length + 1;
  },

  ReSekaiWeb_PickName: function () {
    var pick = Module.reSekaiPick;
    var text = (pick && pick.name) || '';
    var size = lengthBytesUTF8(text) + 1;
    var ptr = _malloc(size);
    stringToUTF8(text, ptr, size);
    return ptr;
  },

  ReSekaiWeb_PickTake: function (destination) {
    var pick = Module.reSekaiPick;
    if (pick && pick.data) HEAPU8.set(pick.data, destination);
    Module.reSekaiPick = null;
  },

  ReSekaiWeb_SyncFs: function () {
    if (typeof FS !== 'undefined' && FS.syncfs) {
      FS.syncfs(false, function (error) { if (error) console.warn('[ReSekaiWeb] IndexedDB sync failed', error); });
    }
  },

  ReSekaiWeb_SyncAndReload: function () {
    var reload = function () { location.reload(); };
    if (typeof FS !== 'undefined' && FS.syncfs) {
      FS.syncfs(false, function (error) { if (error) console.warn('[ReSekaiWeb] IndexedDB sync failed', error); reload(); });
    } else {
      reload();
    }
  },
});
