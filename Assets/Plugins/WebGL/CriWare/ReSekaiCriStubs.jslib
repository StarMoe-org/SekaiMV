// WebGL only: JavaScript functions the CRI LE libraries import for features the ReSekai apps do not use
// (microphone input, ASR output to Web Audio). The game's CRI C# references the C side of both, so the
// imports must exist for the page to link; here they report "not available" and do nothing.
var ReSekaiCriStubs = {
  JSMIC_Initialize: function () { return 0; },
  JSMIC_Finalize: function () {},
  JSMIC_IsAvailable: function () { return 0; },
  JSMIC_Create: function () { return 0; },
  JSMIC_Destroy: function () {},
  JSMIC_Start: function () { return 0; },
  JSMIC_Stop: function () {},
  JSMIC_GetSamplingRate: function () { return 0; },
  JSMIC_SetDataCallback: function () {},
  WAASRJS_Setup: function () { return 0; },
  WAASRJS_Start: function () {},
  WAASRJS_Stop: function () {},
  WAASRJS_Destroy: function () {}
};
mergeInto(LibraryManager.library, ReSekaiCriStubs);
