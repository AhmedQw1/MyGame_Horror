import {edit} from './rep.mjs';
edit('Scripts/Screens.cs',[[`Main(); Solo(); room = new RoomView`,`if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) root.style.display = DisplayStyle.None; // test copies without a screen cannot draw text
            Main(); Solo(); room = new RoomView`]]);
