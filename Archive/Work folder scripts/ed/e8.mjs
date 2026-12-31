import {edit} from './rep.mjs';
edit('Scripts/PlayerAvatar.cs',[[`        /// <summary>The server has its own clock for things that take time. Too early is not refused, it only has to wait for the rest.</summary>
        /// <summary>Lets the test ask for things a player could never reach.</summary>
        public void SendUseForTest(Interactable it) => UseRpc(it);
`,`        /// <summary>Lets the test ask for things a player could never reach.</summary>
        public void SendUseForTest(Interactable it) => UseRpc(it);
        /// <summary>The server has its own clock for things that take time. Too early is not refused, it only has to wait for the rest.</summary>
`]]);
edit('Editor/Works.NewMap.cs',[[`float w = r.x1 - r.x0, d = r.z1 - r.z0; Face(Mat("floor hall"), r.Center, Vector3.right * w, Vector3.forward * d, mid, 2); Face(Mat("ceiling sheet"), r.Center + Vector3.up * r.h, Vector3.right * w, Vector3.back * d, mid, 2); Solid("Floor " + r.name, r.Center + Vector3.down * 0.25f, new Vector3(w, 0.5f, d));
                Shell.Tubes(r.Center.x - w / 4,`,`float wide = r.x1 - r.x0, deep = r.z1 - r.z0; Face(Mat("floor hall"), r.Center, Vector3.right * wide, Vector3.forward * deep, mid, 2); Face(Mat("ceiling sheet"), r.Center + Vector3.up * r.h, Vector3.right * wide, Vector3.back * deep, mid, 2); Solid("Floor " + r.name, r.Center + Vector3.down * 0.25f, new Vector3(wide, 0.5f, deep));
                Shell.Tubes(r.Center.x - wide / 4,`],[`Shell.Tubes(r.Center.x + w / 4,`,`Shell.Tubes(r.Center.x + wide / 4,`]]);
