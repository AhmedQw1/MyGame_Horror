import fs from 'fs';let p,f;const open=n=>{f='proj/Assets/MonsterSuit/'+n;p=fs.readFileSync(f,'utf8')},save=()=>fs.writeFileSync(f,p);
const r=(x,y)=>{if(!p.includes(x))throw f+' miss '+x;p=p.replace(x,()=>y)};
open('Scripts/Puppet.cs');
p=p.replace(/(public class Puppet : MonoBehaviour\s*\{)/,`$1
        /// <summary>How far the floor is below someone who walks by the walking map, which floats a hand above the real floor.</summary>
        public static float Floor(Vector3 feet, float was)
        {
            float want = Physics.Raycast(feet + Vector3.up * 0.45f, Vector3.down, out var hit, 1f, ~0, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<Unity.Netcode.NetworkObject>() == null ? hit.point.y - feet.y : was;
            return Mathf.MoveTowards(was, Mathf.Clamp(want, -0.4f, 0.3f), Time.deltaTime * 1.5f);
        }
`);if(!p.includes('static float Floor'))throw 'puppet';save();
open('Scripts/Guest.cs');
r('visual.localPosition = Vector3.up * Mathf.Abs(Mathf.Sin(bob)) * (kind == GuestKind.Drape || kind == GuestKind.Aunt ? 0.05f : 0f);','floor = Puppet.Floor(transform.position, floor);\n            visual.localPosition = Vector3.up * (floor + Mathf.Abs(Mathf.Sin(bob)) * (kind == GuestKind.Drape || kind == GuestKind.Aunt ? 0.05f : 0f));');
r('rest, bob, moodFor;','rest, bob, moodFor, floor;');save();
open('Scripts/Hush.cs');
r('            if (visual.gameObject.activeSelf == Hidden.Value)','            floor = Puppet.Floor(transform.position, floor);\n            visual.localPosition = Vector3.up * floor;\n            if (visual.gameObject.activeSelf == Hidden.Value)');
r('        public Transform visual, head,','        float floor;\n        public Transform visual, head,');save();
open('Scripts/GameDirector.cs');r('if (now == Phase.Ended && Saved.Value > 0) PlayerPrefs','if (now == Phase.Ended && Saved.Value > 0 && !AutoTest.On) PlayerPrefs');save();
open('Scripts/AutoTest.cs');r('        IEnumerator Start()','        /// <summary>Test games never touch the saved progress.</summary>\n        public static bool On => Arg("-mstest") != null || Arg("-msmenu") != null;\n\n        IEnumerator Start()');save();
