import {edit} from './rep.mjs';
edit('Editor/Interface.cs',[[`Setup.Layers(); var scenes = AllScenes();`,`Setup.Layers(); if (System.Array.IndexOf(a, "-testmap") >= 0) NewMap.Test(); var scenes = AllScenes();`]]);
