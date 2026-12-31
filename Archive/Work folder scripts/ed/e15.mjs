import {edit} from './rep.mjs';
edit('Scripts/BoardView.cs',[[`var r = doc.rootVisualElement; r.styleSheets`,`var r = doc.rootVisualElement; if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) r.style.display = DisplayStyle.None; r.styleSheets`]]);
