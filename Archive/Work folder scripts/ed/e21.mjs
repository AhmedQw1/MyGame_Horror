import {edit} from './rep.mjs';
edit('Scripts/RoomView.cs',[[`public void Enter() { openKind`,`public void Enter() { if (!AutoTest.Runs || O.roomLan == false) _ = NetRoute.Measure(); openKind`]]);
