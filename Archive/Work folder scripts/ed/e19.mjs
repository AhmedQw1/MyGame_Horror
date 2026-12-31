import {edit} from './rep.mjs';
edit('Scripts/PlayerAvatar.cs',[
[`if ((at - good).sqrMagnitude < 4f) { astray = false; credit = 5f; return true; }`,`if ((at - good).sqrMagnitude < 4f) { astray = false; credit = 1f; return true; }`],
[`stuck = false; if (b.y < -6f) return float.MaxValue; var flat`,`stuck = false; if (b.y < -6f) return float.MaxValue; if (!Physics.Raycast(b + Vector3.up * 0.6f, Vector3.down, 5f, 1, QueryTriggerInteraction.Ignore)) { stuck = true; return 0; } /* nothing under them: never a place to come back to */ var flat`],
]);
