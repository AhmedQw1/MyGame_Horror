import {ed} from './ed.mjs'
ed('Editor/Outside.cs',[['grass = { G("Grass0", 26), G("Grass1", 26), G("Tuft0", 34) }','grass = { G("Sward0", 30), G("Sward1", 32), G("Sward2", 36) }']])
ed('Editor/Outside.Graves.cs',[['"Weed0", "Grass0", "Fern0", "Tuft0", "Bramble0", "Grass1",','"Weed0", "Sward1", "Fern0", "Sward2", "Bramble0", "Sward0",']])
ed('Editor/Outside.Old.cs',[['{ "Tuft0", "Grass0", "Weed0", "Grass1", "Herb0", "Tuft0", "Weed1", "Fern0" }','{ "Sward1", "Sward0", "Weed0", "Sward2", "Herb0", "Sward1", "Weed1", "Fern0" }']])
