import {edit} from './rep.mjs';
edit('Scripts/HudView.cs',[[`if (callUntil > 0) { float left = callUntil - Time.time;`,`call.style.visibility = menu ? Visibility.Hidden : Visibility.Visible; if (callUntil > 0) { float left = callUntil - Time.time;`]]);
edit('Scripts/RoomView.cs',[[`Ui.Text(a, "This is you", "h2");`,`Ui.Text(a, "This is you", "h2 overfield");`],[`Ui.Text(q, "Join a room", "h2");`,`Ui.Text(q, "Join a room", "h2 overfield");`]]);
edit('Resources/Style.uss',[[`.h2 { font-size: 40px;`,`.overfield { margin-bottom: 10px; }
.setrow > .field { height: 52px; }
.h2 { font-size: 40px;`]]);
