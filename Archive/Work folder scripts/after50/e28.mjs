import {ed} from './ed.mjs'
ed('Editor/Art.cs',[
['{ "truck paint", T(','{ "paving", T("concrete_floor_worn_001", 3.4f, "3a3934", 0.4f) }, { "kerb", T("concrete_slab_wall", 3.6f, "45443e", 0.5f) }, { "truck paint", T('],
['            var tint = look != null ? look.tint : color','            if (key == "MascotsOld") normal = Tex("Props/Mascots_normal"); /* the same heads, only the paint is older */\n            var tint = look != null ? look.tint : color'],
['bool heads = key == "Mascots",','bool heads = key == "Mascots" || key == "MascotsOld",'],
])
ed('Editor/Outside.cs',[
['Beam("wall slab", V(x + R(-0.01f, 0.01f), (a + b) / 2 - 0.16f','Beam("kerb", V(x + R(-0.01f, 0.01f), (a + b) / 2 - 0.16f'],
['Beam("floor worn", V(x + q * (0.535f','Beam("paving", V(x + q * (0.535f'],
])
