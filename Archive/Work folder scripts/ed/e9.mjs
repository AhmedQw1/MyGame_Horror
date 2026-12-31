import {edit} from './rep.mjs';
edit('Scripts/AutoTest.cs',[[`o.voice = 1; o.roomLevel`,`o.voice = 0; /* a test never opens a real microphone */ o.roomLevel`]]);
edit('Scripts/AutoTest.Crew.cs',[[`case "talk": { double at = 0;`,`case "talk": { double at = 0; Options.Now.voice = 2;`]]);
edit('Scripts/Options.cs',[[`    /// <summary>Everything the player can change in the settings. Saved as one small text file next to the game's other data.</summary>
    /// <summary>Somebody you never want to play with again.</summary>
    [Serializable] public class Blocked_ { public string id = "", name = ""; }

`,`    /// <summary>Somebody you never want to play with again.</summary>
    [Serializable] public class Blocked_ { public string id = "", name = ""; }

    /// <summary>Everything the player can change in the settings. Saved as one small text file next to the game's other data.</summary>
`]]);
