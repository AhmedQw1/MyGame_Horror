import {ed} from './ed.mjs'; import fs from 'fs'
ed('Editor/Art.cs',[['{ "wall gate brick", T("factory_brick", 1.6f, "624536") }','{ "wall gate brick", T("factory_brick", 1.6f, "624536") }, { "wall works brick", T("factory_brick", 2.7f, "60392f") }']])
ed('Editor/Shell.cs',[['{ "Yard", S("floor dock", "wall brick", 0, "wall brick", null) }','{ "Yard", S("floor dock", "wall works brick", 0, "wall works brick", null) }']])
ed('Editor/Grounds.cs',[['const string red = "wall brick"','const string red = "wall works brick"']])
ed('Editor/Outside.cs',[['"wall brick"','"wall works brick"',true]])
