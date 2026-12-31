import {edit} from './rep.mjs';
edit('Scripts/Online/Crew.cs',[
[`m.stay = State.phase == Together.Room ? Stay.Room : Stay.Loading; m.heard`,`m.stay = State.phase == Together.Room ? Stay.Room : m.stay == Stay.Playing ? Stay.Playing : Stay.Loading; /* somebody who comes in late already stands in the night when this is called */ m.heard`],
[`if (!net.IsServer || client == NetworkManager.ServerClientId) return; var m = By(client); if (m == null) return; Debug.Log("[Room] " + m.Called + (m.left`,`if (!net.IsServer || net.ShutdownInProgress || client == NetworkManager.ServerClientId) return; var m = By(client); if (m == null) return; Debug.Log("[Room] " + m.Called + (m.left`],
]);
